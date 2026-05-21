using Heimdall.Shared;
using Microsoft.AspNetCore.Identity;

namespace Heimdall.Server.Data
{
    // Diese Klasse wird einmal beim Start ausgeführt und legt die nötigen Daten an falls sie noch nicht existieren
    public sealed class DbInitializer
    {
        // Legt beim ersten Start die drei Rollen und den Admin-Benutzer an
        public static async Task SeedIdentityAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var logger = serviceProvider.GetRequiredService<ILogger<DbInitializer>>();

            string[] roleNames = { Roles.Admin, Roles.PenTester, Roles.User };

            // Admin-Daten kommen aus der appsettings.json – wenn die fehlen machen wir nichts
            var adminEmail = config["InitialAdmin:Email"];
            var adminPassword = config["InitialAdmin:Password"];

            if (string.IsNullOrEmpty(adminEmail) || string.IsNullOrEmpty(adminPassword))
            {
                return;
            }

            // Alle drei Rollen anlegen falls sie noch nicht existieren
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Den ersten Admin-Benutzer anlegen – aber nur wenn er noch nicht existiert
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var admin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true  // E-Mail-Bestätigung überspringen – das ist ein internes System
                };

                var result = await userManager.CreateAsync(admin, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, Roles.Admin);
                }
                else
                {
                    // Wenn das Anlegen fehlschlägt, schreibe ich die Fehler in den Log
                    foreach (var error in result.Errors)
                    {
                        logger.LogError("Identity Seeding fehlerhaft: {Description}", error.Description);
                    }
                }

                logger.LogInformation("Identity Seeding erfolgreich.");
            }
        }
    }
}
