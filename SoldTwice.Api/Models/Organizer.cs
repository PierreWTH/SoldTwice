namespace SoldTwice.Api.Models;

public class Organizer
{
   public long Id { get; set; } 
   public required string Name { get; set; }
   public string? Siret { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }
}