using System.Net.Http.Headers;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoldTwice.Api.Data;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;
using Testcontainers.MsSql;

namespace SoldTwice.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _db =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();
    
    private readonly string _jwtKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseSetting("Jwt:Key", _jwtKey);
        builder.UseEnvironment("Testing");
    }

    public async Task InitializeAsync()
    {
        await _db.StartAsync();
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SoldTwiceContext>();
        await context.Database.MigrateAsync();
    }

    public new async Task DisposeAsync() => await _db.DisposeAsync();
    
    public async Task<T> SeedAsync<T>(T entity) where T : class
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SoldTwiceContext>();
        db.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }
    
    public async Task<HttpClient> CreateClientAsAsync(UserRole role, long? organizerId = null)
    {
        var user = await SeedAsync(new User
        {
            Email = $"{Guid.NewGuid():N}@soldtwice.test",
            Role = role,
            OrganizerId = organizerId,
            PasswordHash = string.Empty,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        using var scope = Services.CreateScope();
        var token = scope.ServiceProvider.GetRequiredService<TokenService>().CreateToken(user);

        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
        return client;
    }
    
    public async Task<T?> FindAsync<T>(long id) where T : class
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SoldTwiceContext>();
        return await db.Set<T>().FindAsync(id);
    }
    
}