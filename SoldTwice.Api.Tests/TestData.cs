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

    public static Task<Event> CreateEventAsync(this ApiFactory factory, long organizerId) =>
        factory.SeedAsync(new Event
        {
            Name = "Event test",
            Location = "Paris",
            Date = DateTime.UtcNow.AddMonths(1),
            Status = EventStatus.Draft,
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
}