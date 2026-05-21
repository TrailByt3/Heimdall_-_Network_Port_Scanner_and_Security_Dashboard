using Heimdall.Server.Data;
using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Dieser Controller verwaltet die Liste der IP-Adressen die gescannt werden sollen
    public sealed class TargetsController(AppDbContext context, ILogger<TargetsController> logger) : ControllerBase
    {
        // Gibt alle Scan-Ziele zurück. Zusätzlich hänge ich dran wann das Ziel zuletzt gescannt wurde.
        // Eingeloggte Benutzer und der Agent dürfen das aufrufen.
        [HttpGet]
        [Authorize(Policy = "AnyUserOrAgent")]
        public async Task<ActionResult<IEnumerable<ScanTargets>>> GetScanTargets()
        {
            try
            {
                // Ich schaue in den Scan-Ergebnissen nach: wann war der letzte Scan pro IP?
                var lastScans = await context.ScanResults
                    .GroupBy(r => r.IpAddress)
                    .Select(g => new
                    {
                        IPAddress = g.Key,
                        MaxTime = g.Max(r => r.TimeStamp)
                    })
                    .Where(x => x.IPAddress != null)
                    .ToDictionaryAsync(x => x.IPAddress, x => x.MaxTime);

                var targets = await context.ScanTargets.ToListAsync();

                // Den letzten Scan-Zeitpunkt an jedes Ziel anhängen
                foreach (var target in targets)
                {
                    if (lastScans.TryGetValue(target.IpAddress, out var lastDate))
                    {
                        target.LastScan = lastDate;
                    }
                }
                return Ok(targets);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Fehler beim Laden der Scan-Ziele.");
                return StatusCode(500, "Datenbankfehler");
            }
        }

        // Fügt ein neues Scan-Ziel hinzu. Nur Admins dürfen das.
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ScanTargets>> PostTarget(ScanTargets target)
        {
            // Zuerst prüfen ob die eingegebene IP-Adresse überhaupt gültig ist
            if (string.IsNullOrWhiteSpace(target.IpAddress) || !IsValidIp(target.IpAddress))
            {
                return BadRequest("Ungültige IP-Adresse.");
            }

            // Das gleiche Ziel darf nicht zweimal hinzugefügt werden
            var exists = await context.ScanTargets.AnyAsync(t => t.IpAddress == target.IpAddress);
            if (exists) return BadRequest("Dieses Ziel existiert bereits");

            try
            {
                context.ScanTargets.Add(target);
                await context.SaveChangesAsync();
                return Ok(target);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fehler beim Speichern: {ex.Message}");
            }
        }

        // Löscht ein Scan-Ziel anhand seiner ID. Nur Admins dürfen das.
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteTarget(int id)
        {
            var target = await context.ScanTargets.FindAsync(id);
            if (target == null)
                return NotFound();

            context.ScanTargets.Remove(target);
            await context.SaveChangesAsync();
            return NoContent();
        }

        // Hilfsmethode: prüft ob ein String eine gültige IPv4 oder IPv6 Adresse ist
        private static bool IsValidIp(string ip)
        {
            return System.Net.IPAddress.TryParse(ip, out _);
        }
    }
}
