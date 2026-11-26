using SoldTwice.Api.Enum;

namespace SoldTwice.Api.Models;

public class User
{
   public long Id { get; set; }
   public string? FirstName { get; set; }
   public string? LastName { get; set; }
   public required string Email { get; set; }
   public required string PasswordHash { get; set; }
   public UserRoles Role { get; set; }
   public DateTime CreatedAt { get; set; }
   public DateTime UpdatedAt { get; set; }
}