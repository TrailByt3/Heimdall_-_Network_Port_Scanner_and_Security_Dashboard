using Heimdall.Shared;
using System.Net.Http.Json;

namespace Heimdall.Client.Services
{
    // Diese Klasse ist für Login und Logout zuständig.
    // Sie ruft die Server-API auf und aktualisiert danach den Login-Status im Browser.
    public class AccountService(HttpClient _httpClient, PersistentAuthenticationStateProvider _authServiceProvider)
    {
        // Login: schickt E-Mail und Passwort an den Server und merkt sich den Benutzer bei Erfolg
        public async Task<bool> LoginAsync(LoginRequest loginRequest)
        {
            // Timeout von 5 Sekunden – wenn der Server nicht antwortet, brich ab
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/login", loginRequest, cts.Token);

                if (response.IsSuccessStatusCode)
                {
                    // Login hat geklappt – jetzt hole ich noch die Rolle des Benutzers
                    var userInfo = await _httpClient.GetFromJsonAsync<UserInfoResponse>("api/user/me");
                    if(userInfo != null && !string.IsNullOrWhiteSpace(userInfo.Role))
                    {
                        // Login-Status im Browser setzen damit [@Authorize] funktioniert
                        _authServiceProvider.NotifyUserLogin(userInfo.Email, userInfo.Role);
                        return true;
                    }
                }
                else
                {
                    // Falsches Passwort oder Benutzer nicht gefunden
                    return false;
                }

            }
            catch(OperationCanceledException)
            {
                // 5 Sekunden sind abgelaufen ohne Antwort
                Console.WriteLine("Login Timeout erreicht.");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"[Fehler]: {ex.Message}");
            }

            return false;
        }

        // Logout: löscht das Cookie auf dem Server und räumt den Login-Status im Browser auf
        public async Task LogoutAsync()
        {
            await _httpClient.PostAsync("api/login/logout?useSessionCookies=true", null);
            _authServiceProvider.NotifyUserLogout();
        }
    }
}
