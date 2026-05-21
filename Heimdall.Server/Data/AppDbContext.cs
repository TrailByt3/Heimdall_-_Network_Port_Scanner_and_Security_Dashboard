using Heimdall.Shared;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server.Data
{
    // Das ist die Datenbankverbindung für die ganze Anwendung.
    // Entity Framework verwendet diese Klasse um Daten in der SQL-Datenbank zu speichern und zu lesen.
    // IdentityDbContext ist die Basisklasse – sie bringt alle Tabellen für Benutzer und Rollen schon mit.
    public class AppDbContext : IdentityDbContext
    {
        // Diese Eigenschaften repräsentieren Tabellen in der Datenbank
        public DbSet<ScanResult> ScanResults { get; set; }   // Tabelle mit allen Scan-Ergebnissen
        public DbSet<ScanTargets> ScanTargets { get; set; }  // Tabelle mit den Scan-Zielen (IP-Adressen)
        public DbSet<ScanPorts> ScanPorts { get; set; }      // Tabelle mit den konfigurierten Ports

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
