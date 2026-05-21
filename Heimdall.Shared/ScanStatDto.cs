namespace Heimdall.Shared
{
    // Diese Klasse enthält die Statistik für einen einzelnen Tag.
    // Sie wird für das Diagramm im Dashboard verwendet.
    public sealed class ScanStatDto
    {
        public DateTime Date { get; set; } // Der Tag für den diese Statistik gilt

        public int Count { get; set; } // Wie viele Scans an diesem Tag gemacht wurden

        public int Critical { get; set; } // Wie viele davon kritische Ports betroffen haben
    }
}
