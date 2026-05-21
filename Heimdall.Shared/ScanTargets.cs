using System.ComponentModel.DataAnnotations.Schema;

namespace Heimdall.Shared
{
    // Ein Scan-Ziel ist eine IP-Adresse die der Agent regelmäßig prüft.
    // Diese Klasse wird sowohl in der Datenbank gespeichert als auch an den Client geschickt.
    public sealed class ScanTargets
    {
        public int Id { get; set; } // Eindeutige ID in der Datenbank

        public string IpAddress { get; set; } = string.Empty; // Die IP-Adresse die gescannt wird

        public string Name { get; set; } = string.Empty; // Ein lesbarer Name z.B. "Webserver"

        // [NotMapped] bedeutet: diese Eigenschaft wird NICHT in der Datenbank gespeichert.
        // Der Wert wird vom Controller erst beim Laden berechnet.
        [NotMapped]
        public DateTime? LastScan { get; set; } // Wann dieses Ziel zuletzt gescannt wurde
    }
}
