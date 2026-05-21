using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Heimdall.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    // Dieser Controller liefert Informationen über den aktuell eingeloggten Benutzer.
    // Der Client ruft das nach dem Login auf um E-Mail und Rolle zu bekommen.
    public sealed class UserController : ControllerBase
    {
        // Gibt die E-Mail und Rolle des gerade eingeloggten Benutzers zurück.
        // Das Cookie im Browser wird automatisch mitgeschickt, damit der Server weiß wer fragt.
        [HttpGet("me")]
        public IActionResult GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name ?? "";
            var role = User.FindFirstValue(ClaimTypes.Role) ?? "";

            return Ok(new UserInfoResponse { Email = email, Role = role });
        }
    }
}