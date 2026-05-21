using System.Net.Http.Json;
using Heimdall.Shared;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Heimdall.Agent.Services
{
    // Diese Klasse kümmert sich um die gesamte Kommunikation mit dem Server.
    // Alle HTTP-Anfragen gehen über diese Klasse.
    public sealed class HeimdallClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HeimdallClient> _logger;

        // Im Konstruktor setze ich den API-Key ein einziges Mal – er wird bei jeder Anfrage automatisch mitgeschickt
        public HeimdallClient(HttpClient httpClient, IOptions<AgentSettings> settings, ILogger<HeimdallClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", settings.Value.ApiKey);
        }

        // Holt alle Scan-Ziele vom Server (IP-Adressen die gescannt werden sollen)
        public async Task<List<ScanTargets>?> GetTargetsAsync(CancellationToken ct = default)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<ScanTargets>>("api/targets", ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Fehler beim Laden der Targets");
                return null;
            }
        }

        // Holt alle Ports die der Agent prüfen soll (z.B. 80, 443, 3389)
        public async Task<List<ScanPorts>?> GetConfiguredPortsAsync(CancellationToken ct = default)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<ScanPorts>>("api/ports", ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Fehler beim Laden der Ports");
                return null;
            }
        }

        // Schickt ein Scan-Ergebnis an den Server – also ob ein Port offen oder zu war
        public async Task SendResultAsync(ScanResult result, CancellationToken ct = default)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/scan", result, ct);
                if (!response.IsSuccessStatusCode)
                    _logger.LogWarning("Server lehnte Scan-Ergebnis ab: {Code}", response.StatusCode);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Fehler beim Senden des Ergebnisses");
            }
        }
    }
}