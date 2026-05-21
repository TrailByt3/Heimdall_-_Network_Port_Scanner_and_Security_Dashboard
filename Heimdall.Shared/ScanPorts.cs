namespace Heimdall.Shared
{
    // Ein konfigurierter Port der vom Agent bei jedem Scan geprüft wird.
    // Kritische Ports lösen einen Alarm aus wenn sie offen sind.
    public sealed class ScanPorts
    {
        public int Id { get; set; } // Eindeutige ID in der Datenbank

        public int PortNumber { get; set; } // Die Portnummer z.B. 80 für HTTP oder 3389 für RDP

        // Wenn true: ein offener Port löst sofort eine Benachrichtigung im Dashboard aus
        public bool IsCritical { get; set; }
    }
}
