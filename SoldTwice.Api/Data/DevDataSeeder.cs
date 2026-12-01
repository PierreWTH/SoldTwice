using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

public static class DevDataSeeder
{
    public static async Task SeedAsync(SoldTwiceContext context, IPasswordHasher<User> hasher)
    {
        if (await context.Organizers.AnyAsync()) return; // déjà rempli
        if (await context.Users.AnyAsync()) return;
        
        var grandRex = new Organizer { Name = "Le Grand Rex", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
        context.Organizers.Add(grandRex);

        var dev = CreateUser("dev@test.com", UserRole.PlatformAdmin);
        context.Users.Add(dev);
        
        await context.SaveChangesAsync();
        
        User CreateUser(string email, UserRole role, long? organizerId = null)
        {
            var user = new User
            {
                Email = email,
                Role = role,
                OrganizerId = organizerId,
                PasswordHash = string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            user.PasswordHash = hasher.HashPassword(user, "test123dev!");
            return user;
        }
    }
    
    
}