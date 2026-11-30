using System.ComponentModel.DataAnnotations;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;
using SoldTwice.Api.Validation;

namespace SoldTwice.Api.Dtos;

public record EventResponse(
    long Id,
    string Name,
    string? Description,
    string Location,
    DateTime Date,
    EventStatus Status,
    long OrganizerId)
{
    public static EventResponse FromEntity(Event e) =>
        new(e.Id, e.Name, e.Description, e.Location, e.Date, e.Status, e.OrganizerId);
}
    
public record CreateEventRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(2000)] string? Description,
    [Required, MaxLength(200)] string Location,
    [Required, FutureDate] DateTime Date,
    [Required] long OrganizerId)

{
    public Event ToEntity() => new()
    {
        Name = Name,
        Description = Description,
        Location = Location,
        Date = Date,
        OrganizerId = OrganizerId,
        Status = EventStatus.Draft,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
}

public record UpdateEventRequest(
    [Required, MaxLength(200)] string Name,
    [Required, MaxLength(2000)] string Description,
    [Required, MaxLength(200)] string Location,
    [Required, FutureDate] DateTime Date)
{
    public void  ApplyTo(Event ev)
    {
        ev.Name = Name;
        ev.Description = Description;
        ev.Location = Location;
        ev.Date = Date;
        ev.UpdatedAt = DateTime.UtcNow;
    }
};
