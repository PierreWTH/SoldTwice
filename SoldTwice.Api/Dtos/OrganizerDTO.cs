using System.ComponentModel.DataAnnotations;
using SoldTwice.Api.Models;
using SoldTwice.Api.Validation;

namespace SoldTwice.Api.Dtos;

public record OrganizerResponse(
    long Id,
    string Name,
    string? Siret)
{
    public static OrganizerResponse FromEntity(Organizer o) =>
        new(o.Id, o.Name, o.Siret);
}
    
public record CreateOrganizerRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(2000)] string? Description,
    [MaxLength(14), Siret] string? Siret)

{
    public Organizer ToEntity() => new()
    {
        Name = Name,
        Siret = Siret,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
}

public record UpdateOrganizerRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(200), Siret] string Siret)
{
    public void  ApplyTo(Organizer ev)
    {
        ev.Name = Name;
        ev.Siret = Siret;
        ev.UpdatedAt = DateTime.UtcNow;
    }
};