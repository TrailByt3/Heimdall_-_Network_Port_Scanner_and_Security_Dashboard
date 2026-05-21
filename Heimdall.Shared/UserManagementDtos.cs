namespace Heimdall.Shared
{
    // Diese Klasse stellt einen Benutzer dar, wie er in der Benutzerverwaltung angezeigt wird.
    // Sie enthält nur die Daten die der Client wirklich braucht – kein Passwort-Hash oder sowas.
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;     // Die interne ID aus der Datenbank
        public string Email { get; set; } = string.Empty;  // E-Mail-Adresse des Benutzers
        public string Role { get; set; } = string.Empty;   // Zugewiesene Rolle
    }

    // Diese Klasse wird benutzt wenn ein Admin einen neuen Benutzer anlegt.
    // Sie enthält alle Felder die dafür nötig sind.
    public class CreateUserRequest
    {
        public string Email { get; set; } = string.Empty;    // E-Mail für den neuen Account
        public string Password { get; set; } = string.Empty; // Passwort für den neuen Account
        public string Role { get; set; } = string.Empty;     // Welche Rolle der neue Benutzer bekommt
    }
}
