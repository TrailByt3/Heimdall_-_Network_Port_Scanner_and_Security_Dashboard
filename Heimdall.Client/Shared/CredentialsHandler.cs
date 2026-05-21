using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Heimdall.Client.Shared
{
    // Dieser Handler wird bei jeder HTTP-Anfrage zwischengeschaltet.
    // Er sorgt dafür dass der Browser das Auth-Cookie automatisch mitschickt.
    // Ohne das würden API-Aufrufe mit 401 (Unauthorized) fehlschlagen.
    public class CredentialsHandler : DelegatingHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // "Include" bedeutet: Cookie immer mitsenden auch bei Cross-Origin-Anfragen
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            return base.SendAsync(request, cancellationToken);
        }
    }
}
