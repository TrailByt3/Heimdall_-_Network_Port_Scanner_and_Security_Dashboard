using Heimdall.Shared;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Heimdall.Agent.Services
{
    // Das ist der Hauptservice des Agents. Er läuft die ganze Zeit im Hintergrund
    // und führt regelmäßig Scans durch. BackgroundService ist eine .NET Klasse für genau sowas.
    public sealed class ScannerService(
     HeimdallClient client,
     ILogger<ScannerService> logger,
     IOptions<AgentSettings> settings,
     IHostApplicationLifetime applicationLifetime,
     ScannerState isScannerRunning) : BackgroundService
    {
        private readonly AgentSettings _settings = settings.Value;
        private HubConnection? _hubConnection;

        // Mit dem Semaphore stelle ich sicher, dass nie mehr als 10 Ports gleichzeitig geprüft werden.
        // Sonst würde der Agent das Netzwerk überlasten.
        private readonly SemaphoreSlim _semaphore = new(10);

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            logger.LogInformation("Heimdall Agent Service gestartet.");

            // Als erstes verbinde ich mich mit dem Server über SignalR
            await SetupHubConnectionInternalAsync(stoppingToken);

            // Diese Schleife läuft solange der Agent aktiv ist
            while (!stoppingToken.IsCancellationRequested)
            {
                if (isScannerRunning.IsEnabled)
                {
                    logger.LogInformation("Starte Scan-Zyklus an Server {Url}", _settings.ServerUrl);
                    try
                    {
                        await PerformScanCycleAsync(stoppingToken);
                        logger.LogInformation("Zyklus abgeschlossen. Warte {Minutes} Min.", _settings.ScanIntervalMinutes);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        logger.LogError(ex, "Fehler im Scan-Zyklus.");
                    }
                }
                else
                {
                    // Der Scanner wurde vom Admin pausiert – nichts tun
                    logger.LogDebug("Scanner ist pausiert...");
                }

                // Warten bis zum nächsten Zyklus. Wenn der Agent gestoppt wird, bricht das hier ab.
                await Task.Delay(TimeSpan.FromMinutes(_settings.ScanIntervalMinutes), stoppingToken);
            }
        }

        // Hier baue ich die Verbindung zum Server auf und sage dem Server was er tun soll wenn Nachrichten kommen
        private async Task SetupHubConnectionInternalAsync(CancellationToken ct)
        {
            // Ich sende bei jeder Anfrage den API-Key im Header mit, damit der Server weiß dass ich der Agent bin
            _hubConnection = new HubConnectionBuilder()
                .WithUrl($"{_settings.ServerUrl}scanhub", options =>
                {
                    options.Headers.Add("X-API-Key", _settings.ApiKey);
                })
                .WithAutomaticReconnect()
                .Build();

            // Wenn der Admin den Scanner ein- oder ausschaltet, bekomme ich das hier mit
            _hubConnection.On<bool>("UpdateScannerStatus", (status) =>
            {
                isScannerRunning.IsEnabled = status;
                logger.LogInformation("Scanner-Status per Fernsteuerung: {Status}", status);
            });

            // Wenn der Admin auf "Sofort scannen" klickt, wird diese Methode aufgerufen
            _hubConnection.On<ScanTargets>("ExecuteSingleScan", async (target) =>
            {
                logger.LogInformation("Manuelle Anforderung für: {Ip}", target.IpAddress);
                var ports = await client.GetConfiguredPortsAsync();
                if (ports != null)
                {
                    await ScanSingleTargetAsync(target, ports, CancellationToken.None);
                    // Scan fertig – ich sage dem Server Bescheid damit er das Dashboard benachrichtigen kann
                    await _hubConnection.InvokeAsync("NotifySingleScanComplete", target.IpAddress);
                }
            });

            await _hubConnection.StartAsync(ct);

            try
            {
                // Ich melde mich beim Server als Agent an. Wenn das fehlschlägt ist der API-Key falsch.
                await _hubConnection.InvokeAsync("RegisterAsAgent", _settings.ApiKey, ct);
                logger.LogInformation("Erfolgreich als Agent registriert.");
            }
            catch (Exception ex)
            {
                logger.LogCritical("API-Key ungültig! {Msg}", ex.Message);
                applicationLifetime.StopApplication();
            }
        }

        // Ich lade alle Ziele und Ports vom Server und starte dann für jedes Ziel einen Scan
        private async Task PerformScanCycleAsync(CancellationToken ct)
        {
            var targets = await client.GetTargetsAsync(ct);
            var ports = await client.GetConfiguredPortsAsync(ct);

            // Wenn keine Ziele oder Ports konfiguriert sind, gibt es nichts zu tun
            if (targets == null || ports == null || targets.Count == 0) return;

            // Alle Ziele werden parallel gescannt
            var targetTasks = targets.Select(t => ScanSingleTargetAsync(t, ports, ct));
            await Task.WhenAll(targetTasks);
        }

        // Für ein einzelnes Ziel prüfe ich alle konfigurierten Ports
        private async Task ScanSingleTargetAsync(ScanTargets target, List<ScanPorts> ports, CancellationToken ct)
        {
            var scanTasks = ports.Select(async portObj =>
            {
                if (ct.IsCancellationRequested) return;

                // Ich warte bis ein freier Slot da ist bevor ich den Port prüfe
                await _semaphore.WaitAsync(ct);
                try
                {
                    bool isOpen = await PortScanner.CheckPortAsync(target.IpAddress, portObj.PortNumber, ct);

                    if (isOpen)
                    {
                        // Port ist offen – das schicke ich an den Server
                        logger.LogWarning("OFFEN: Port {Port} an {Ip}", portObj.PortNumber, target.IpAddress);
                        await client.SendResultAsync(new ScanResult(portObj.PortNumber, target.IpAddress, portObj.IsCritical, isOpen: true));
                    }
                    else
                    {
                        // Port ist geschlossen – ich speichere das damit man es in der History sieht
                        logger.LogInformation("GESCHLOSSEN: Port {Port} an {Ip}", portObj.PortNumber, target.IpAddress);
                        await client.SendResultAsync(new ScanResult(portObj.PortNumber, target.IpAddress, portObj.IsCritical, isOpen: false));
                    }
                }
                finally
                {
                    // Slot freigeben damit der nächste Port geprüft werden kann
                    _semaphore.Release();
                }
            });

            await Task.WhenAll(scanTasks);
        }

        // Wenn der Service beendet wird, gebe ich den Semaphore frei damit kein Speicher verloren geht
        public override void Dispose()
        {
            _semaphore.Dispose();
            base.Dispose();
        }
    }
}
