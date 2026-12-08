using System.Security.Claims;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Data;

public static class EventQueries
{
    public static IQueryable<Event> VisibleTo(this IQueryable<Event> events, ClaimsPrincipal user)
    {
        var isPlatformAdmin = user.IsInRole(nameof(UserRole.PlatformAdmin));
        var isManager = user.IsInRole(nameof(UserRole.OrganizerAdmin))
                        || user.IsInRole(nameof(UserRole.OrganizerStaff));
        var organizerId = isManager ? user.GetOrganizerId() : null;

        return events.Where(e => e.Status == EventStatus.Published
                                 || isPlatformAdmin
                                 || e.OrganizerId == organizerId);
    }
}