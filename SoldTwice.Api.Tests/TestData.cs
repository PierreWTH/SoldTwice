using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

public static class TestData
{
    public static string UniqueCode() =>
        $"C{Guid.NewGuid():N}"[..12].ToUpperInvariant();

    public static Task<Organizer> CreateOrganizerAsync(this ApiFactory factory) =>
        factory.SeedAsync(new Organizer
        {
            Name = "Org test",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

    public static Task<Event> CreateEventAsync(this ApiFactory factory, long organizerId, EventStatus status = EventStatus.Draft) =>
        factory.SeedAsync(new Event
        {
            Name = "Event test",
            Location = "Paris",
            Date = DateTime.UtcNow.AddMonths(1),
            Status = status,
            OrganizerId = organizerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

    public static Task<PromoCode> CreatePromoCodeAsync(
        this ApiFactory factory, long organizerId, string? code = null) =>
        factory.SeedAsync(new PromoCode
        {
            Code = code ?? UniqueCode(),
            DiscountPercent = 20,
            MaxUses = 100,
            ValidFrom = DateTime.UtcNow,
            ValidUntil = DateTime.UtcNow.AddDays(30),
            OrganizerId = organizerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
    
    public static Task<TicketCategory> CreateTicketCategoryAsync(
        this ApiFactory factory, long eventId) =>
        factory.SeedAsync(new TicketCategory()
        {
            Name = "Category test",
            Description = "Category de test",
            Price = 30,
            Quota = 1000,
            SalesStart = DateTime.Now,
            SalesEnd = DateTime.Now.AddDays(8),
            EventId = eventId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
}