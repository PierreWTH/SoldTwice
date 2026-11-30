using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoldTwice.Api.Data;
using Testcontainers.MsSql;

namespace SoldTwice.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _db =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());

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
    
    
}