using Heimdall.Server.Data;
using Heimdall.Server.Hubs;
using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Heimdall.Server
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Die Anwendung mit der SQL Server Datenbank verbinden
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ASP.NET Identity für Benutzerverwaltung und Rollen einrichten
            builder.Services.AddIdentityApiEndpoints<IdentityUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<AppDbContext>();

            builder.Services.AddHttpContextAccessor();

            // Beide Authorization-Handler registrieren
            builder.Services.AddSingleton<IAuthorizationHandler, AgentOrAdminHandler>();
            builder.Services.AddSingleton<IAuthorizationHandler, AnyUserOrAgentHandler>();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.Name = "HeimdallAuth";
                options.Cookie.HttpOnly = true;
                options.LoginPath = "/login";
                // Die Session wird automatisch verlängert solange der Benutzer aktiv ist
                options.SlidingExpiration = true;
                options.Cookie.MaxAge = null;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            // Alle Berechtigungs-Policies definieren
            builder.Services.AddAuthorizationBuilder()
                .AddPolicy("AgentOrAdmin", policy =>
                    policy.AddRequirements(new AgentOrAdminRequirement()))
                .AddPolicy("AnyUserOrAgent", policy =>
                    policy.AddRequirements(new AnyUserOrAgentRequirement()))
                .AddPolicy("AdminOnly", policy => policy.RequireRole(Roles.Admin))
                .AddPolicy("PenTester", policy => policy.RequireRole(Roles.Admin, Roles.PenTester))
                .AddPolicy("User", policy => policy.RequireRole(Roles.Admin, Roles.PenTester, Roles.User));

            builder.Services.AddControllers();
            builder.Services.AddSignalR();

            var app = builder.Build();

            // Beim ersten Start den Admin-Benutzer und die Rollen anlegen
            using (var scope = app.Services.CreateScope())
            {
                await DbInitializer.SeedIdentityAsync(scope.ServiceProvider);
            }

            // --- PIPELINE KONFIGURATION ---

            if (app.Environment.IsDevelopment())
            {
                app.UseWebAssemblyDebugging();
            }

            app.UseHttpsRedirection();

            app.UseBlazorFrameworkFiles();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapIdentityApi<IdentityUser>();
            app.MapControllers();
            app.MapHub<ScanHub>("/scanhub");

            app.MapFallbackToFile("index.html");

            app.Run();
        }
    }
}