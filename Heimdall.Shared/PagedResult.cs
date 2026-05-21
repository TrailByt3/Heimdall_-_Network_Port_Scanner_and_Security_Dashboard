namespace Heimdall.Shared
{
    // Diese Klasse wird benutzt wenn man nicht alles auf einmal laden will.
    // Zum Beispiel: 1000 Scan-Ergebnisse werden in Seiten á 20 Einträgen aufgeteilt.
    // Das <T> bedeutet: diese Klasse funktioniert mit beliebigen Datentypen.
    public class PagedResult<T>
    {
        public int TotalCount { get; set; } // Wie viele Einträge es insgesamt gibt

        public int Page { get; set; } // Welche Seite gerade angezeigt wird (fängt bei 1 an)

        public int PageSize { get; set; } // Wie viele Einträge pro Seite angezeigt werden

        public List<T> Results { get; set; } = new(); // Die eigentlichen Daten dieser Seite

        // Berechnet automatisch wie viele Seiten es gibt – Math.Ceiling rundet immer auf
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
