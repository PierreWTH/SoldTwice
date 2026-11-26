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
    
    
}