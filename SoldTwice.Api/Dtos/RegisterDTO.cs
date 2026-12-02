using System.ComponentModel.DataAnnotations;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Dtos;

public record RegisterRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(12), MaxLength(128)] string Password,
    [MaxLength(100)] string? FirstName,
    [MaxLength(100)] string? LastName)
{
    public User ToEntity() => new()
    {
        Email = Email.Trim().ToLowerInvariant(),
        FirstName = FirstName,
        LastName = LastName,
        Role = UserRole.Customer,
        PasswordHash = string.Empty,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
}

public record UserResponse(long Id, string Email, string? FirstName, string? LastName, UserRole Role)
{
    public static UserResponse FromEntity(User u) => new(u.Id, u.Email, u.FirstName, u.LastName, u.Role);
}