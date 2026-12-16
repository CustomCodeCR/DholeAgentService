using System.Security.Claims;

namespace Dhole.Agent.Api.Authorization;

// Machine-only metadata capability. Human role grants and wildcard scopes do not authorize this endpoint.
public static class RouteCatalogAuthorization
{
    public const string Scope = "dhole.agent.internal.third-party-route-catalog.view";
    private static readonly Guid GatewayDiscoveryId = Guid.Parse("31b0f3f4-9187-4667-b85c-b871ce6399ab");

    public static bool Allows(HttpContext http) =>
        http.User.Identity?.IsAuthenticated == true &&
        HasDiscoveryIdentity(http.User) &&
        !http.User.Claims.Any(c => c.Type is "session_id" or "sid" or "impersonation" or "impersonator_id" or "impersonated_by") &&
        http.User.HasClaim("integration_source", "dhole-route-discovery") &&
        http.User.HasClaim("integration_target", "agents") &&
        http.User.Claims.Where(c => c.Type is "scope" or "scp" or "scopes")
            .SelectMany(c => c.Value.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries))
            .Contains(Scope, StringComparer.Ordinal);

    private static bool HasDiscoveryIdentity(ClaimsPrincipal user)
    {
        var ids = user.Claims.Where(c => c.Type is "sub" or "user_id" or "nameidentifier" ||
            c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).ToArray();
        return ids.Length > 0 && ids.All(id => Guid.TryParse(id, out var parsed) && parsed == GatewayDiscoveryId);
    }
}
