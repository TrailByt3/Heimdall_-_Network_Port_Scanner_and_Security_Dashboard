using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Heimdall.Server.Hubs
{
    // Das hier ist der SignalR-Hub. SignalR ermöglicht Echtzeit-Kommunikation zwischen Server und Browser.
    // Jeder der sich verbindet (Agent oder Browser) bekommt eine eigene Verbindung zu dieser Klasse.
    // Die Policy "AnyUserOrAgent" erlaubt sowohl eingeloggte User als auch den Agent per API-Key.
    [Authorize(Policy = "AnyUserOrAgent")]
    public sealed class ScanHub(IConfiguration configuration) : Hub
    {
        // Diese Methode wird vom Agent aufgerufen, wenn er sich beim Server anmeldet.
        // Ich prüfe hier ob der API-Key stimmt – wenn nicht, trenne ich die Verbindung sofort.
        public async Task RegisterAsAgent(string apiKey)
        {
            var configKey = configuration["AgentSettings:ApiKey"];
            if (string.IsNullOrEmpty(configKey) || apiKey != configKey)
            {
                // API-Key ist falsch – Verbindung abbrechen
                Context.Abort();
                return;
            }

            // API-Key stimmt – Agent wird zur Gruppe "Agents" hinzugefügt
            // Später kann ich Nachrichten gezielt nur an Agents schicken
            await Groups.AddToGroupAsync(Context.ConnectionId, "Agents");
        }

        // Nur Admins und PenTester dürfen den Scanner ein- oder ausschalten.
        // Der Befehl wird an alle verbundenen Agents weitergeleitet.
        // Außerdem werden alle Browser-Clients über den neuen Status informiert.
        [Authorize(Policy = "PenTester")]
        public async Task ToggleScanner(bool enable)
        {
            await Clients.Group("Agents").SendAsync("UpdateScannerStatus", enable);
            await Clients.All.SendAsync("ReceiveScannerState", enable);
        }

        // Hier kann ein Admin oder PenTester einen sofortigen Scan für ein bestimmtes Ziel anfordern.
        // Der Befehl geht direkt an alle Agents in der Gruppe.
        [Authorize(Policy = "PenTester")]
        public async Task RequestSingleScan(ScanTargets target)
        {
            await Clients.Group("Agents").SendAsync("ExecuteSingleScan", target);
        }

        // Der Agent ruft diese Methode auf, wenn er mit dem Sofort-Scan fertig ist.
        // Ich leite die Meldung an alle Browser weiter, damit das Dashboard eine Benachrichtigung anzeigen kann.
        public async Task NotifySingleScanComplete(string ipAddress)
        {
            await Clients.All.SendAsync("SingleScanComplete", ipAddress);
        }
    }
}
