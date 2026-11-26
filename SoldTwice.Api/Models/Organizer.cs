namespace SoldTwice.Api.Models;

public class Organizer
{
   public long Id { get; set; } 
   public required string Name { get; set; }
   public string? Siret { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }
   public ICollection<Event> Events { get; set; } = [];
   public ICollection<User> Users { get; set; } = [];
   public ICollection<PromoCode> PromoCodes { get; set; } = [];
}