using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Models;

public class Ticket
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public required string HolderName { get; set; }
    public required decimal PricePaid  { get; set; }
    public DateTime? UsedAt { get; set; }
    public TicketStatus Status { get; set; } 
    public long OrderId { get; set; }
    public required Order Order { get; set; } = null!;
    public long TicketCategoryId { get; set; }
    public TicketCategory TicketCategory { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}