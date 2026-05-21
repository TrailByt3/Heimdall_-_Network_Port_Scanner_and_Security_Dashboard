using Heimdall.Agent.Services;
using Xunit;

namespace Heimdall.Tests;

// Tests für den ScannerState – besonders das Thread-safe Verhalten
public class ScannerStateTests
{
    // Der Standardwert soll "aktiv" (true) sein, also der Scanner läuft nach dem Start
    [Fact]
    public void ScannerState_DefaultValue_IsTrue()
    {
        var state = new ScannerState();
        Assert.True(state.IsEnabled);
    }

    // Der Scanner soll sich deaktivieren lassen
    [Fact]
    public void ScannerState_SetFalse_ReturnsFalse()
    {
        var state = new ScannerState();
        state.IsEnabled = false;
        Assert.False(state.IsEnabled);
    }

    // Gleichzeitiger Schreib- und Lesezugriff aus verschiedenen Threads darf keinen Fehler verursachen.
    // Das ist wichtig weil SignalR-Callbacks und der Scanner-Loop in verschiedenen Threads laufen.
    [Fact]
    public async Task ScannerState_ConcurrentAccess_NoException()
    {
        var state = new ScannerState();
        var tasks = new List<Task>();

        // 50 Schreib-Tasks und 50 Lese-Tasks gleichzeitig starten
        for (int i = 0; i < 50; i++)
        {
            var value = i % 2 == 0;
            tasks.Add(Task.Run(() => state.IsEnabled = value));
            tasks.Add(Task.Run(() => _ = state.IsEnabled));
        }

        // Kein Fehler sollte auftreten
        await Task.WhenAll(tasks);
    }
}
