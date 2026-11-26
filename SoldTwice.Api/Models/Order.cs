using SoldTwice.Api.Enum;

namespace SoldTwice.Api.Models;

public class Order
{
   public long Id { get; set; }
   public decimal Amount { get; set; }
   public long UserId { get; set; }
   public User User { get; set; } = null!;
   public OrderStatus Status { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }public required string PaymentReference { get; set; }
}