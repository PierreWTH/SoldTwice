using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Data;

public class SoldTwiceContext(DbContextOptions<SoldTwiceContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Organizer> Organizers { get; set; } = null!;
    public DbSet<Event> Events { get; set; } = null!;
    public DbSet<TicketCategory> TicketCategories { get; set; } = null!;
    public DbSet<Ticket> Tickets { get; set; } = null!;
    public DbSet<PromoCode> PromoCodes { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Email).HasMaxLength(256);
            user.HasIndex(u => u.Email).IsUnique();
            user.Property(u => u.Role).HasConversion<string>().HasMaxLength(30);
            user.Property(u => u.FirstName).HasMaxLength(100);
            user.Property(u => u.LastName).HasMaxLength(100);
            user.Property(u => u.PasswordHash).HasMaxLength(256);

            // On ne supprime pas les commandes d'un utilisateur supprimé
            user.HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Organizer>(organizer =>
        {
            organizer.Property(o => o.Siret).HasMaxLength(14);
            organizer.HasIndex(o => o.Siret).IsUnique();
            organizer.Property(o => o.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<Event>(ev =>
        {
            ev.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
            ev.Property(e => e.Name).HasMaxLength(200);
            ev.Property(e => e.Location).HasMaxLength(200);
            ev.Property(e => e.Description).HasMaxLength(2000);
        });

        modelBuilder.Entity<TicketCategory>(category =>
        {
            category.Property(c => c.Price).HasPrecision(10, 2);
            category.Property(c => c.Name).HasMaxLength(100);
            category.Property(c => c.Description).HasMaxLength(1000);

            // On ne de supprime pas une catégorie qui a déjà vendu des billets
            category.HasMany(c => c.Tickets)
                .WithOne(t => t.TicketCategory)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ticket>(ticket =>
        {
            ticket.Property(t => t.Code).HasMaxLength(64);
            ticket.HasIndex(t => t.Code).IsUnique();
            ticket.Property(t => t.PricePaid).HasPrecision(10, 2);
            ticket.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            ticket.Property(t => t.HolderName).HasMaxLength(200);
        });

        modelBuilder.Entity<Order>(order =>
        {
            order.Property(o => o.Amount).HasPrecision(10, 2);
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
            order.Property(o => o.PaymentReference).HasMaxLength(100);
            order.HasIndex(o => o.PaymentReference).IsUnique();
        });

        modelBuilder.Entity<PromoCode>(promo =>
        {
            promo.Property(p => p.Code).HasMaxLength(50);
            promo.Property(p => p.DiscountPercent).HasPrecision(5, 2);
            promo.HasIndex(p => new { p.OrganizerId, p.Code }).IsUnique();
        });
    }
}

