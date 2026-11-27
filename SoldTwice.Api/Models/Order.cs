using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Models;

public class Order
{
   public long Id { get; set; }
   public decimal Amount { get; set; }
   public long UserId { get; set; }
   public User User { get; set; } = null!;
   public OrderStatus Status { get; set; }
   public string? PaymentReference { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }
   public ICollection<Ticket> Tickets { get; set; } = [];
   public long? PromoCodeId { get; set; }
   public PromoCode? PromoCode { get; set; }
}