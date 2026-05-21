using Heimdall.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using Xunit;
using Microsoft.AspNetCore.Http;
using Heimdall.Server.Controllers;

namespace Heimdall.Tests;

// Tests für den UserManagementController – besonders der Selbstschutz beim Löschen
public class UserManagementControllerTests
{
    // Hilfsmethode: erstellt einen Mock des UserManagers weil keine echte Identity-DB benötigt wird
    private static Mock<UserManager<IdentityUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<IdentityUser>>();
        return new Mock<UserManager<IdentityUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    // Hilfsmethode: setzt den eingeloggten Benutzer im Controller-Kontext (für User.GetUserId)
    private static void SetControllerUser(UserManagementController controller, string userId)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = principal }
        };
    }

    // Ein Admin darf sich nicht selbst löschen – das soll 400 Bad Request zurückgeben
    [Fact]
    public async Task DeleteUser_SelfDelete_ReturnsBadRequest()
    {
        var userManagerMock = CreateUserManagerMock();

        // GetUserId so einrichten dass es dieselbe ID zurückgibt wie die angefragte
        userManagerMock.Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns("user-123");

        var controller = new UserManagementController(userManagerMock.Object);
        SetControllerUser(controller, "user-123");

        var result = await controller.DeleteUser("user-123");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(400, badRequest.StatusCode);
    }

    // Wenn ein Benutzer nicht gefunden wird, soll 404 zurückgegeben werden
    [Fact]
    public async Task DeleteUser_UserNotFound_ReturnsNotFound()
    {
        var userManagerMock = CreateUserManagerMock();
        userManagerMock.Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns("admin-999");
        userManagerMock.Setup(m => m.FindByIdAsync("other-user")).ReturnsAsync((IdentityUser?)null);

        var controller = new UserManagementController(userManagerMock.Object);
        SetControllerUser(controller, "admin-999");

        var result = await controller.DeleteUser("other-user");

        Assert.IsType<NotFoundResult>(result);
    }

    // Ein erfolgreiches Löschen soll 204 NoContent zurückgeben
    [Fact]
    public async Task DeleteUser_Success_ReturnsNoContent()
    {
        var userManagerMock = CreateUserManagerMock();
        var targetUser = new IdentityUser { Id = "target-456", Email = "target@test.com" };

        userManagerMock.Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns("admin-999");
        userManagerMock.Setup(m => m.FindByIdAsync("target-456")).ReturnsAsync(targetUser);
        userManagerMock.Setup(m => m.DeleteAsync(targetUser)).ReturnsAsync(IdentityResult.Success);

        var controller = new UserManagementController(userManagerMock.Object);
        SetControllerUser(controller, "admin-999");

        var result = await controller.DeleteUser("target-456");

        Assert.IsType<NoContentResult>(result);
    }
}
