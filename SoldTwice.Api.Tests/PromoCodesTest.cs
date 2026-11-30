using System.Net;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

public class PromoCodesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object NewPromoCode(string code) => new
    {
        code,
        discountPercent = 20,
        maxUses = 100,
        validFrom = DateTime.UtcNow,
        validUntil = DateTime.UtcNow.AddDays(30)
    };
    
    [Fact]
    public async Task Create_SameCodeOnOtherOrganizer_ReturnsCreated()
    {
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var existing = await factory.CreatePromoCodeAsync(orgA.Id);

        var response = await _client.PostAsJsonAsync(
            $"/api/organizers/{orgB.Id}/promocodes", NewPromoCode(existing.Code));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Get_CodeOfOtherOrganizer_ReturnsNotFound()
    {
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var codeOfA = await factory.CreatePromoCodeAsync(orgA.Id);

        var response = await _client.GetAsync($"/api/organizers/{orgB.Id}/promocodes/{codeOfA.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}