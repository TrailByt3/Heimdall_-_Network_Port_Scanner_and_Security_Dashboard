using Heimdall.Shared;
using Microsoft.AspNetCore.Authorization;

// Diese Anforderung wird für die "AgentOrAdmin"-Policy verwendet
public record AgentOrAdminRequirement : IAuthorizationRequirement;

// Diese Anforderung wird für die "AnyUserOrAgent"-Policy verwendet
// Sie erlaubt jeden eingeloggten User ODER einen Agent mit gültigem API-Key
public record AnyUserOrAgentRequirement : IAuthorizationRequirement;

// Dieser Handler prüft ob die Anfrage von einem Admin/PenTester oder einem Agent mit API-Key kommt.
// context.Resource ist der HttpContext – das ist zuverlässiger als IHttpContextAccessor in Singletons.
public class AgentOrAdminHandler(IConfiguration config)
    : AuthorizationHandler<AgentOrAdminRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AgentOrAdminRequirement requirement)
    {
        // Eingeloggte Admins und PenTester dürfen durch
        if (context.User.Identity?.IsAuthenticated == true &&
            (context.User.IsInRole(Roles.Admin) || context.User.IsInRole(Roles.PenTester)))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Alternativ: Agent mit gültigem API-Key im Header darf durch.
        // ASP.NET Core legt den HttpContext als Resource in den AuthorizationHandlerContext.
        if (context.Resource is HttpContext httpContext &&
            httpContext.Request.Headers.TryGetValue("X-API-Key", out var extractedKey) &&
            extractedKey == config["AgentSettings:ApiKey"])
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

// Dieser Handler prüft ob die Anfrage von IRGENDEINEM eingeloggten User oder einem Agent kommt.
// Das wird z.B. für den SignalR-Hub benötigt, damit alle User Echtzeit-Updates empfangen können.
public class AnyUserOrAgentHandler(IConfiguration config)
    : AuthorizationHandler<AnyUserOrAgentRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, AnyUserOrAgentRequirement requirement)
    {
        // Jeder eingeloggte User (egal welche Rolle) darf durch
        if (context.User.Identity?.IsAuthenticated == true)
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Alternativ: Agent mit gültigem API-Key darf auch durch
        if (context.Resource is HttpContext httpContext &&
            httpContext.Request.Headers.TryGetValue("X-API-Key", out var extractedKey) &&
            extractedKey == config["AgentSettings:ApiKey"])
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
