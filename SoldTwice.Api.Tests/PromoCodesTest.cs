using System.Net;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class PromoCodesTests(ApiFactory factory)
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    
    private static object NewPromoCode(string code, int fromDays = 0, int untilDays = 30)
    {
        var now = DateTime.UtcNow;
        return new
        {
            code,
            discountPercent = 20,
            maxUses = 100,
            validFrom = now.AddDays(fromDays),
            validUntil = now.AddDays(untilDays)
        };
    }

    [Fact]
    public async Task Create_SameCodeOnOtherOrganizer_ReturnsCreated()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var existing = await factory.CreatePromoCodeAsync(orgA.Id);

        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{orgB.Id}/promocodes", NewPromoCode(existing.Code));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Get_CodeOfOtherOrganizer_ReturnsNotFound()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var codeOfA = await factory.CreatePromoCodeAsync(orgA.Id);

        var response = await client.GetAsync($"/api/organizers/{orgB.Id}/promocodes/{codeOfA.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Theory]
    [InlineData(0, 30, HttpStatusCode.Created)]      // période normale
    [InlineData(10, 10, HttpStatusCode.BadRequest)]  // fin = début
    [InlineData(30, 0, HttpStatusCode.BadRequest)]   // fin avant début
    public async Task Create_ValidityPeriod_ReturnsExpectedStatus(
        int fromDays, int untilDays, HttpStatusCode expected)
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var org = await factory.CreateOrganizerAsync();

        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{org.Id}/promocodes",
            NewPromoCode(TestData.UniqueCode(), fromDays, untilDays));

        Assert.Equal(expected, response.StatusCode);
    }
}