namespace Heimdall.Shared
{
    // Diese Klasse wird vom Server zurückgeschickt, wenn man fragt wer gerade eingeloggt ist.
    // Der Client braucht die E-Mail und die Rolle um das Menü richtig anzuzeigen.
    public sealed class UserInfoResponse
    {
        public string Email { get; set; } = string.Empty; // Die E-Mail des eingeloggten Benutzers

        public string Role { get; set; } = string.Empty;  // Die Rolle (Admin, PenTester oder User)
    }
}
