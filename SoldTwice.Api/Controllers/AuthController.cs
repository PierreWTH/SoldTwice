using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(SoldTwiceContext context, IPasswordHasher<User> hasher, TokenService tokenService): ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var alreadyExist = await context.Users.AnyAsync(u => u.Email == email);
        
        if (alreadyExist) return Conflict("Email already exist");
        
        var u = request.ToEntity();
        u.PasswordHash = hasher.HashPassword(u, request.Password);
        
        context.Users.Add(u);
        await context.SaveChangesAsync();
        
        return StatusCode(StatusCodes.Status201Created, UserResponse.FromEntity(u));
        
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await context.Users.SingleOrDefaultAsync(u => u.Email == email);

        if (user is null) return Unauthorized("Invalid credentials");
        
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed) return Unauthorized("Invalid credentials");

        return Ok(tokenService.CreateToken(user));
        
    }
    
}