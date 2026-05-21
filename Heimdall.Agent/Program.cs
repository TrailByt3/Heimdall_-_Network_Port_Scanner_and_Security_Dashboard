using Heimdall.Agent.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Polly;
using Polly.Extensions.Http;

namespace Heimdall.Agent
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Host ist der Container für die Anwendung – er kümmert sich um Start, Stop und alle Services
            var builder = Host.CreateApplicationBuilder(args);

            // Einstellungen aus appsettings.json laden (Server-URL, API-Key, Intervall)
            builder.Services.Configure<AgentSettings>(builder.Configuration.GetSection("AgentSettings"));

            // Den HTTP-Client registrieren der mit dem Server spricht
            // Polly sorgt dafür dass er bei Fehlern automatisch nochmal versucht
            builder.Services.AddHttpClient<HeimdallClient>((serviceProvider, client) =>
            {
                client.BaseAddress = new Uri(builder.Configuration["AgentSettings:ServerUrl"] ?? "https://localhost:7139/");
            })
                .AddPolicyHandler(PollyPolicies.GetRetryPolicy());

            // ScannerState als Singleton – es soll nur eine Instanz davon geben
            builder.Services.AddSingleton<ScannerState>();

            // ScannerService ist der eigentliche Hintergrundservice der die Scans durchführt
            builder.Services.AddHostedService<ScannerService>();

            IHost host = builder.Build();
            await host.RunAsync();            
        }        
    }
}