using Heimdall.Shared;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Heimdall.Server.Controllers;
using Heimdall.Server.Data;
using Xunit;
using Heimdall.Server.Hubs;
using Moq;

namespace Heimdall.Tests;

// Tests für den ScanController – den wichtigsten Endpunkt der Scan-Ergebnisse entgegennimmt
public class ScanControllerTests
{
    // Hilfsmethode: baut eine In-Memory-Datenbank damit keine echte SQL-Verbindung nötig ist
    private static AppDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;
        return new AppDbContext(options);
    }

    // Hilfsmethode: erstellt einen Mock für SignalR, weil im Test kein echter Hub läuft
    private static IHubContext<ScanHub> CreateHubContextMock()
    {
        var mockClients = new Mock<IHubClients>();
        var mockClientProxy = new Mock<IClientProxy>();
        mockClients.Setup(c => c.All).Returns(mockClientProxy.Object);

        var mockHub = new Mock<IHubContext<ScanHub>>();
        mockHub.Setup(h => h.Clients).Returns(mockClients.Object);
        return mockHub.Object;
    }

    // Ein Scan-Ergebnis mit gültiger IP und Port soll gespeichert werden und 200 OK zurückgeben
    [Fact]
    public async Task PostScanResult_ValidInput_ReturnsOk()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_ValidInput_ReturnsOk));
        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "192.168.1.1", Port = 80 };

        var response = await controller.PostScanResult(result);

        // Prüfen ob der Status 200 OK zurückgegeben wurde
        var okResult = Assert.IsType<Microsoft.AspNetCore.Mvc.OkResult>(response);
        Assert.Equal(200, okResult.StatusCode);

        // Prüfen ob der Datensatz wirklich in der Datenbank gespeichert wurde
        Assert.Equal(1, await context.ScanResults.CountAsync());
    }

    // Eine ungültige IP-Adresse soll mit 400 Bad Request abgelehnt werden
    [Fact]
    public async Task PostScanResult_InvalidIp_ReturnsBadRequest()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_InvalidIp_ReturnsBadRequest));
        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "keine-ip", Port = 80 };

        var response = await controller.PostScanResult(result);

        var badRequest = Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(response);
        Assert.Equal(400, badRequest.StatusCode);
    }

    // Port 0 ist kein gültiger Port und soll abgelehnt werden
    [Fact]
    public async Task PostScanResult_PortZero_ReturnsBadRequest()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_PortZero_ReturnsBadRequest));
        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "10.0.0.1", Port = 0 };

        var response = await controller.PostScanResult(result);

        Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(response);
    }

    // Port 65536 liegt über dem maximalen Wert und soll abgelehnt werden
    [Fact]
    public async Task PostScanResult_Port65536_ReturnsBadRequest()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_Port65536_ReturnsBadRequest));
        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "10.0.0.1", Port = 65536 };

        var response = await controller.PostScanResult(result);

        Assert.IsType<Microsoft.AspNetCore.Mvc.BadRequestObjectResult>(response);
    }

    // Port 65535 ist der höchste gültige Port und soll akzeptiert werden
    [Fact]
    public async Task PostScanResult_Port65535_ReturnsOk()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_Port65535_ReturnsOk));
        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "10.0.0.1", Port = 65535 };

        var response = await controller.PostScanResult(result);

        Assert.IsType<Microsoft.AspNetCore.Mvc.OkResult>(response);
    }

    // Wenn ein Port als kritisch konfiguriert ist, soll das IsCritical-Flag im Ergebnis gesetzt werden
    [Fact]
    public async Task PostScanResult_CriticalPort_SetsCriticalFlag()
    {
        using var context = CreateInMemoryContext(nameof(PostScanResult_CriticalPort_SetsCriticalFlag));

        // Port 443 als kritisch in der Datenbank anlegen
        context.ScanPorts.Add(new ScanPorts { PortNumber = 443, IsCritical = true });
        await context.SaveChangesAsync();

        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var result = new ScanResult { IpAddress = "10.0.0.1", Port = 443 };
        await controller.PostScanResult(result);

        // Prüfen ob das gespeicherte Ergebnis als kritisch markiert wurde
        var saved = await context.ScanResults.FirstAsync();
        Assert.True(saved.IsCritical);
    }

    // Die Paginierung soll funktionieren: Seite 1 mit pagesize 2 soll nur 2 Ergebnisse liefern
    [Fact]
    public async Task GetScanResults_Pagination_ReturnsCorrectPage()
    {
        using var context = CreateInMemoryContext(nameof(GetScanResults_Pagination_ReturnsCorrectPage));

        // 5 Testeinträge einfügen
        for (int i = 0; i < 5; i++)
        {
            context.ScanResults.Add(new ScanResult { IpAddress = $"10.0.0.{i}", Port = 80 });
        }
        await context.SaveChangesAsync();

        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var response = await controller.GetScanResults(page: 1, pagesize: 2);

        var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(response.Result);
        var paged = Assert.IsType<PagedResult<ScanResult>>(ok.Value);
        Assert.Equal(2, paged.Results.Count);
        Assert.Equal(5, paged.TotalCount);
    }

    // Ich teste, dass GetStats eine Liste von ScanStatDto zurueckgibt
    [Fact]
    public async Task GetStats_WithData_ReturnsScanStatDtoList()
    {
        using var context = CreateInMemoryContext(nameof(GetStats_WithData_ReturnsScanStatDtoList));

        context.ScanResults.Add(new ScanResult
        {
            IpAddress = "10.0.0.1",
            Port = 80,
            TimeStamp = DateTime.UtcNow,
            IsCritical = true
        });
        await context.SaveChangesAsync();

        var hub = CreateHubContextMock();
        var controller = new ScanController(context, hub);

        var response = await controller.GetStats();

        var ok = Assert.IsType<Microsoft.AspNetCore.Mvc.OkObjectResult>(response);
        var stats = Assert.IsAssignableFrom<IEnumerable<ScanStatDto>>(ok.Value);
        Assert.NotEmpty(stats);
    }
}
