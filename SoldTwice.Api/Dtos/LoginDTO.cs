using System.ComponentModel.DataAnnotations;

namespace SoldTwice.Api.Dtos;

public record LoginRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(128)] string Password);

public record TokenResponse(string AccessToken, DateTime ExpiresAt);