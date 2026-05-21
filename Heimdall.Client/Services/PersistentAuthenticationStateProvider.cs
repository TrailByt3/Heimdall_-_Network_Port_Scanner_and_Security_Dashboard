using Heimdall.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using System.Security.Claims;

namespace Heimdall.Client.Services
{
    // Diese Klasse verwaltet den Login-Status des Benutzers im Browser.
    // Blazor WASM fragt sie, wenn es wissen will ob jemand eingeloggt ist und welche Rolle er hat.
    public class PersistentAuthenticationStateProvider(HttpClient httpClient) : AuthenticationStateProvider
    {
        // Hier merke ich mir den aktuell eingeloggten Benutzer
        private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

        // Diese Methode wird von Blazor aufgerufen um den Login-Status abzufragen
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            // Wenn der Benutzer schon eingeloggt ist, gebe ich das direkt zurück ohne Serveranfrage
            if (_currentUser.Identity?.IsAuthenticated == true)
                return new AuthenticationState(_currentUser);

            try
            {
                // Nach einem Browser-Refresh frage ich den Server ob das Cookie noch gültig ist
                var userInfo = await httpClient.GetFromJsonAsync<UserInfoResponse>("api/user/me");
                if (userInfo != null && !string.IsNullOrWhiteSpace(userInfo.Email))
                {
                    NotifyUserLogin(userInfo.Email, userInfo.Role);
                    return new AuthenticationState(_currentUser);
                }
            }
            catch
            {
                // Fehler beim Abrufen bedeutet: nicht eingeloggt – einfach ignorieren
            }

            // Nicht eingeloggt – leeren Benutzer zurückgeben
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        // Wird nach einem erfolgreichen Login aufgerufen um den Benutzer im Speicher zu setzen
        public void NotifyUserLogin(string email, string role)
        {
            // Claims sind Informationen über den Benutzer – hier speichere ich E-Mail und Rolle
            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, email),
                new(ClaimTypes.Role, role)
            ], "CustomAuth");

            _currentUser = new ClaimsPrincipal(identity);

            // Alle Komponenten die den Login-Status anzeigen werden jetzt aktualisiert
            var authState = Task.FromResult(new AuthenticationState(_currentUser));
            NotifyAuthenticationStateChanged(authState);
        }

        // Wird nach dem Logout aufgerufen um den Benutzer aus dem Speicher zu entfernen
        public void NotifyUserLogout()
        {
            _currentUser = new(new ClaimsIdentity());
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_currentUser)));
        }
    }
}
