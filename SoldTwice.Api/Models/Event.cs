using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Models;

public class Event
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string Location { get; set; }
    public required DateTime Date { get; set; }
    public long OrganizerId { get; set; }
    public Organizer Organizer { get; set; } = null!;
    public ICollection<TicketCategory> TicketCategories { get; set; } = [];
    public EventStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
}