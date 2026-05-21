using Polly;
using Polly.Extensions.Http;

namespace Heimdall.Agent;

// Polly ist eine Bibliothek für Fehlerbehandlung bei HTTP-Anfragen.
// Hier sage ich ihr: wenn eine Anfrage fehlschlägt, versuche es nochmal.
public static class PollyPolicies
{
    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        // Bei Netzwerkproblemen oder Serverfehlern (5xx) wird 3x wiederholt.
        // Die Wartezeit verdoppelt sich jedes Mal: 2s, 4s, 8s
        // Bei 404 (Seite nicht gefunden) wird NICHT wiederholt – das ist kein Netzwerkproblem.
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
    }
}