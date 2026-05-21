using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = "AdminOnly")]
    // Dieser Controller verwaltet Benutzer – anlegen, auflisten, löschen. Nur Admins dürfen das.
    public sealed class UserManagementController(UserManager<IdentityUser> userManager) : ControllerBase
    {
        // Gibt alle Benutzer zurück zusammen mit ihrer Rolle (Admin, PenTester, User)
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await userManager.Users.ToListAsync();
            var userList = new List<UserDto>();

            foreach (var u in users)
            {
                var roles = await userManager.GetRolesAsync(u);
                userList.Add(new UserDto { Id = u.Id, Email = u.Email ?? "", Role = roles.FirstOrDefault() ?? "User" });
            }
            return Ok(userList);
        }

        // Legt einen neuen Benutzer an und weist ihm direkt eine Rolle zu
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            var newUser = new IdentityUser { UserName = request.Email, Email = request.Email, EmailConfirmed = true };

            var result = await userManager.CreateAsync(newUser, request.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(newUser, request.Role);
                return Ok();
            }

            return BadRequest(result.Errors);
        }

        // Löscht einen Benutzer – aber man darf sich nicht selbst löschen
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            // Sicherheitscheck: der eingeloggte Admin darf sich nicht selbst löschen
            var currentUserId = userManager.GetUserId(User);
            if (id == currentUserId)
                return BadRequest("Du kannst dich nicht selbst löschen.");

            var user = await userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var result = await userManager.DeleteAsync(user);
            return result.Succeeded ? NoContent() : BadRequest(result.Errors);
        }
    }
}