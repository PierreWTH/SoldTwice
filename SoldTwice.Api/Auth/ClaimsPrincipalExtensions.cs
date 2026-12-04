using System.Security.Claims;

/// <summary>
/// Extension methods on ClaimsPrincipal to read the authenticated user's claims (from the JWT).
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static long? GetOrganizerId(this ClaimsPrincipal user) =>
        long.TryParse(user.FindFirstValue("organizer_id"), out var id) ? id : null;

    public static bool BelongsTo(this ClaimsPrincipal user, long organizerId) =>
        user.GetOrganizerId() == organizerId;
}