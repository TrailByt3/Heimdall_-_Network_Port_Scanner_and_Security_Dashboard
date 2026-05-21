namespace Heimdall.Shared
{
    // Diese Klasse enthält die Daten die beim Login eingegeben werden.
    // Sie wird vom Client an den Server geschickt um den Benutzer anzumelden.
    public sealed class LoginRequest
    {
        public string Email { get; set; } = string.Empty; // Die E-Mail-Adresse

        public string Password { get; set; } = string.Empty; // Das eingegebene Passwort
    }
}
