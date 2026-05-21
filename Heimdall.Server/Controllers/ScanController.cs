using Heimdall.Server.Data;
using Heimdall.Server.Hubs;
using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Dieser Controller empfängt Scan-Ergebnisse vom Agent und stellt sie dem Dashboard bereit
    public sealed class ScanController(AppDbContext context, IHubContext<ScanHub> hubContext) : ControllerBase
    {
        // Nimmt ein Scan-Ergebnis vom Agent entgegen und speichert es in der Datenbank
        // Nur der Agent oder ein Admin darf das aufrufen
        [HttpPost]
        [Authorize(Policy = "AgentOrAdmin")]
        public async Task<IActionResult> PostScanResult([FromBody] ScanResult result)
        {
            // Ich prüfe ob die IP gültig ist – falsche IPs werden abgelehnt
            if (!System.Net.IPAddress.TryParse(result.IpAddress, out _))
                return BadRequest("Ungültige IP Adresse.");

            // Port muss zwischen 1 und 65535 liegen – das ist der gültige Bereich
            if (result.Port < 1 || result.Port > 65535)
                return BadRequest("Port muss zwischen 1 und 65535 liegen.");

            // Ich schaue nach ob dieser Port in der Datenbank als kritisch markiert ist
            bool isCritical = await context.ScanPorts.AnyAsync(x => x.PortNumber == result.Port && x.IsCritical);

            try
            {
                result.IsCritical = isCritical;
                result.TimeStamp = DateTime.UtcNow;

                context.ScanResults.Add(result);
                await context.SaveChangesAsync();

                // Alle verbundenen Browser bekommen sofort Bescheid – das Dashboard aktualisiert sich automatisch
                await hubContext.Clients.All.SendAsync("UpdateLastScan", result.IpAddress, result.TimeStamp);

                // Nur wenn der Port offen UND kritisch ist, schicke ich einen Alarm ans Dashboard
                if (isCritical && result.IsOpen)
                {
                    await hubContext.Clients.All.SendAsync("ReceiveScanAlert", result.IpAddress, result.Port);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fehler beim Speichern in die Datenbank: {ex.Message}");
            }
        }

        // Gibt eine Liste aller Scan-Ergebnisse zurück – aufgeteilt in Seiten damit nicht alles auf einmal geladen wird
        [HttpGet]
        [Authorize(Policy = "User")]
        public async Task<ActionResult<object>> GetScanResults([FromQuery] int page = 1, [FromQuery] int pagesize = 20, CancellationToken ct = default)
        {
            if (page < 1) page = 1;

            if (pagesize > 100) pagesize = 100;
            if (pagesize < 1) pagesize = 10;

            var query = context.ScanResults.AsQueryable();
            var totalCount = await query.CountAsync(ct);

            // AsNoTracking spart Speicher weil EF die Objekte nicht im Änderungs-Tracking behält
            var result = await query
                .AsNoTracking()
                .OrderByDescending(r => r.TimeStamp)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .ToListAsync(ct);

            return Ok(new PagedResult<ScanResult>
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pagesize,
                Results = result
            });
        }

        // Gibt Statistiken der letzten 7 Tage zurück – wird für das Donut-Diagramm im Dashboard gebraucht
        [HttpGet("stats")]
        [Authorize(Policy = "User")]
        public async Task<ActionResult> GetStats(CancellationToken ct = default)
        {
            var sevenDaysAgo = DateTime.UtcNow.Date.AddDays(-7);

            var stats = await context.ScanResults
                .Where(r => r.TimeStamp >= sevenDaysAgo)
                .GroupBy(r => r.TimeStamp.Date)
                .Select(g => new ScanStatDto
                {
                    Date = g.Key,
                    Count = g.Count(),
                    Critical = g.Count(x => x.IsCritical && x.IsOpen)
                })
                .OrderBy(x => x.Date)
                .ToListAsync(ct);

            return Ok(stats);
        }
    }
}
