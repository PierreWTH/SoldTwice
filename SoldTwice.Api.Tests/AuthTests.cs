using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    private static RegisterRequest NewUser(string? email = null) =>
        new(email ?? $"{Guid.NewGuid():N}@soldtwice.test", "MotDePasseSolide123!", "Pierre", "Dev");
    
    [Fact]
    public async Task Register_ValidRequest_ReturnsCreated()
    {
        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/register",  NewUser());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Register_WithAlreadyUsedMail_ReturnsConflict()
    {
        var user = NewUser();
        await _anonymousClient.PostAsJsonAsync("/api/auth/register", user);
        
        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/register",  user);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
    
    [Fact]
    public async Task Register_WithAdminRole_ReturnsCustomerRole()
    {
        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/register", new
        {
            email = $"{Guid.NewGuid():N}@soldtwice.test",
            firstname = "pierre",
            password = "MotDePasseSolide123!",
            role = "PlatformAdmin"
        });

        var user = await response.Content.ReadFromJsonAsync<UserResponse>();
        
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(UserRole.Customer, user!.Role);
    }
    
    [Fact]
    public async Task Login_WithValidRequest_ReturnsOk()
    {
        var user = NewUser();
        await _anonymousClient.PostAsJsonAsync("/api/auth/register", user);

        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.Email, user.Password));
        
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>();
        
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrEmpty(token!.AccessToken));
    } 
    
    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsNotFound()
    {
        var user = NewUser();
        await _anonymousClient.PostAsJsonAsync("/api/auth/register", user);

        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/login", new LoginRequest(user.Email, "test"));
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }  
    
    [Fact]
    public async Task Login_WithInvalidEmail_ReturnsNotFound()
    {
        var user = NewUser();
        await _anonymousClient.PostAsJsonAsync("/api/auth/register", user);

        var response = await _anonymousClient.PostAsJsonAsync("/api/auth/login", new LoginRequest("test@test.com", user.Email));
        
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }   
    
    [Fact]
    public async Task ProtectedRoute_TokenSignedWithOtherKey_ReturnsUnauthorized()
    {
        var otherKey = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(48));
        var forgedToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = "SoldTwice",
            Audience = "SoldTwice.Api",
            Expires = DateTime.UtcNow.AddMinutes(10),
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Role, "PlatformAdmin")]),
            SigningCredentials = new SigningCredentials(otherKey, SecurityAlgorithms.HmacSha256)
        });

        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", forgedToken);

        var response = await client.GetAsync("/api/organizers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }  
}