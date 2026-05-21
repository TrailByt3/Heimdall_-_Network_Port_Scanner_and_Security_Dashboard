using Heimdall.Client.Services;
using Heimdall.Client.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

namespace Heimdall.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            // Die gleichen Rollen-Policies wie auf dem Server definieren
            // Nur der Browser kennt sie so auch und kann Seiten entsprechend ausblenden
            builder.Services.AddAuthorizationCore(options =>
            {
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("PenTester", policy => policy.RequireRole("Admin", "PenTester"));
                options.AddPolicy("User", policy => policy.RequireRole("Admin", "PenTester", "User"));
            });

            // CascadingAuthenticationState stellt den Login-Status allen Komponenten zur Verfügung
            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddMudServices();

            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            // Der AuthStateProvider fragt den Server ob das Cookie noch gültig ist
            builder.Services.AddScoped<PersistentAuthenticationStateProvider>(sp =>
                new PersistentAuthenticationStateProvider(sp.GetRequiredService<HttpClient>()));
            builder.Services.AddScoped<AuthenticationStateProvider>(sp
                => sp.GetRequiredService<PersistentAuthenticationStateProvider>());

            // Der CredentialsHandler sorgt dafür dass das Auth-Cookie bei jeder Anfrage mitgeschickt wird
            // Ohne das würde der Browser das Cookie bei API-Aufrufen weglassen
            builder.Services.AddTransient<CredentialsHandler>();

            builder.Services.AddScoped(sp =>
            {
                var handler = sp.GetRequiredService<CredentialsHandler>();
                handler.InnerHandler = new HttpClientHandler();
                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
                };
            });

            builder.Services.AddScoped<AccountService>();

            await builder.Build().RunAsync();
        }
    }
}
