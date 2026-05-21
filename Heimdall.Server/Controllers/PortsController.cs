using Heimdall.Server.Data;
using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // Dieser Controller verwaltet die konfigurierten Ports – welche Ports werden gescannt und welche sind kritisch
    public sealed class PortsController(AppDbContext context) : ControllerBase
    {
        // Gibt alle gespeicherten Ports zurück.
        // Eingeloggte Benutzer und der Agent dürfen das aufrufen.
        [HttpGet]
        [Authorize(Policy = "AnyUserOrAgent")]
        public async Task<ActionResult<IEnumerable<ScanPorts>>> GetScanPorts()
        {
            try
            {
                var targets = await context.ScanPorts.ToListAsync();
                return Ok(targets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Datenbankfehler: {ex.Message}");
            }
        }

        // Fügt einen neuen Port hinzu – doppelte Ports werden mit einer Fehlermeldung abgelehnt
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ScanPorts>> PostTarget(ScanPorts port)
        {
            try
            {
                var exists = await context.ScanPorts.AnyAsync(p => p.PortNumber == port.PortNumber);
                if (exists)
                {
                    return BadRequest($"Der Port {port.PortNumber} ist bereits konfiguriert.");
                }

                context.ScanPorts.Add(port);
                await context.SaveChangesAsync();
                return Ok(port);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Fehler beim Speichern: {ex.Message}");
            }
        }

        // Aktualisiert einen vorhandenen Port, z.B. um das IsCritical-Flag zu ändern
        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> UpdatePort(int id, [FromBody] ScanPorts updatedPort)
        {
            if (id != updatedPort.Id)
                return BadRequest("Id-Konflikt");

            context.Entry(updatedPort).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await context.ScanPorts.AnyAsync(e => e.Id == id))
                    return NotFound();
                else
                    throw;
            }
            return NoContent();
        }

        // Löscht einen Port aus der Konfiguration
        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeletePort(int id)
        {
            var port = await context.ScanPorts.FindAsync(id);
            if (port == null)
                return NotFound();

            context.ScanPorts.Remove(port);
            await context.SaveChangesAsync();
            return NoContent();
        }
    }
}
