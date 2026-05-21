namespace Heimdall.Shared
{
    // Hier sind alle Rollennamen als Konstanten gespeichert.
    // So kann man sich beim Tippen keine Fehler erlauben, weil man immer Roles.Admin schreibt statt "Admin".
    public sealed class Roles
    {
        public const string Admin = "Admin";        // Darf alles
        public const string PenTester = "PenTester"; // Darf scanen und Ergebnisse sehen
        public const string User = "User";          // Darf nur lesen
    }
}
