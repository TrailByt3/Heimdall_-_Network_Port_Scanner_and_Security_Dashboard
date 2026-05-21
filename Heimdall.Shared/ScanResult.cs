using System.ComponentModel.DataAnnotations.Schema;

namespace Heimdall.Shared
{
    // Ein Scan-Ergebnis wird jedes Mal gespeichert wenn der Agent einen Port geprüft hat.
    // Sowohl offene als auch geschlossene kritische Ports werden gespeichert.
    public sealed class ScanResult 
    {
        public int Id { get; set; } // Eindeutige ID in der Datenbank

        public int Port { get; set; } // Der Port der geprüft wurde z.B. 443

        public string IpAddress { get; set; } = string.Empty; // Die IP-Adresse die gescannt wurde

        public DateTime TimeStamp { get; set; } = DateTime.UtcNow; // Wann der Scan stattgefunden hat

        public bool IsCritical { get; set; } // Ob dieser Port als kritisch eingestuft ist

        // Ob der Port beim Scan offen war.
        // false bedeutet: kritischer Port war geschlossen – das wird auch gespeichert
        public bool IsOpen { get; set; }

        // Leerer Konstruktor wird von Entity Framework gebraucht
        public ScanResult() { }

        // Dieser Konstruktor wird vom Agent benutzt um ein Ergebnis zu erstellen
        public ScanResult(int targetPort, string targetIp, bool isCritical, bool isOpen = true)
        {
            Port = targetPort;
            IpAddress = targetIp;
            IsCritical = isCritical;
            IsOpen = isOpen;
        }
    }
}
