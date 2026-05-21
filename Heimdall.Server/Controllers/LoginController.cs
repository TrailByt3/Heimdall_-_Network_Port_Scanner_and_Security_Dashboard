using Heimdall.Shared;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Heimdall.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Dieser Controller kümmert sich um Login und Logout
    public sealed class LoginController(SignInManager<IdentityUser> signInManager, UserManager<IdentityUser> userManager) : ControllerBase
    {
        // Wenn jemand sich einloggt, prüfe ich die Daten und setze ein Cookie im Browser
        // Das Cookie sorgt dafür dass der Benutzer angemeldet bleibt
        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Erst suche ich den Benutzer anhand der E-Mail
            var user = await userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                // Keinen Benutzer gefunden – Zugriff verweigern
                return Unauthorized();
            }

            // Passwort prüfen – isPersistent=true bedeutet das Cookie bleibt auch nach dem Browser schließen
            var result = await signInManager.PasswordSignInAsync(user, request.Password, isPersistent: true, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                return Ok();
            }

            // Passwort war falsch
            return Unauthorized();
        }

        // Beim Logout lösche ich das Cookie – danach ist der Benutzer nicht mehr eingeloggt
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
            return Ok();
        }
    }
}
