using Heimdall.Agent.Services;
using Xunit;

namespace Heimdall.Tests;

// Tests für den PortScanner – die Kernfunktion des Agents
public class PortScannerTests
{
    // Ein tatsächlich offener Port soll als offen erkannt werden.
    // Hier wird Port 80 auf google.com genutzt – der sollte im Netz immer erreichbar sein.
    [Fact(Skip = "Benötigt Netzwerkzugriff – nur im Integrationstest ausführen")]
    public async Task CheckPortAsync_OpenPort_ReturnsTrue()
    {
        var result = await PortScanner.CheckPortAsync("142.250.185.46", 80, CancellationToken.None);
        Assert.True(result);
    }

    // Ein geschlossener Port soll korrekt als geschlossen erkannt werden.
    // Port 19999 auf localhost sollte im Normalfall nicht belegt sein.
    [Fact]
    public async Task CheckPortAsync_ClosedPort_ReturnsFalse()
    {
        var result = await PortScanner.CheckPortAsync("127.0.0.1", 19999, CancellationToken.None);
        Assert.False(result);
    }

    // Wenn der CancellationToken bereits abgebrochen ist, soll eine OperationCanceledException geworfen werden.
    [Fact]
    public async Task CheckPortAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        // Einen bereits abgebrochenen Token erstellen
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            PortScanner.CheckPortAsync("10.255.255.1", 80, cts.Token));
    }

    // Eine ungültige IP-Adresse soll nicht zu true führen, sondern false zurückgeben.
    [Fact]
    public async Task CheckPortAsync_InvalidHost_ReturnsFalse()
    {
        var result = await PortScanner.CheckPortAsync("0.0.0.0", 9999, CancellationToken.None);
        Assert.False(result);
    }
}
