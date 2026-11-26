namespace SoldTwice.Api.Models;

public class PromoCode
{
   public long Id { get; set; } 
   public required string Code { get; set; }
   public decimal DiscountPercent { get; set; }
   public int MaxUses { get; set; }
   public int UsesCount { get; set; }
   public DateTime ValidFrom { get; set; }
   public DateTime ValidUntil { get; set; }
   public required Organizer Organizer { get; set; }
   public long OrganizerId { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }
}