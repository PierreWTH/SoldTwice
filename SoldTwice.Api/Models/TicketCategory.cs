namespace SoldTwice.Api.Models;

public class TicketCategory
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required decimal Price { get; set; }
    public required int Quota { get; set; }
    public long EventId { get; set; }
    public Event Event { get; set; } = null!;
    public DateTime SalesStart { get; set; }
    public DateTime SalesEnd { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = [];
}