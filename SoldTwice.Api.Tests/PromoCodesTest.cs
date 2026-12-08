using System.Net;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class PromoCodesTests(ApiFactory factory)
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    
    private static object NewPromoCode(string code, int fromDays = 0, int untilDays = 30, decimal discount = 20)
    {
        var now = DateTime.UtcNow;
        return new
        {
            code,
            discountPercent = discount,
            maxUses = 100,
            validFrom = now.AddDays(fromDays),
            validUntil = now.AddDays(untilDays)
        };
    }

    [Fact]
    public async Task Create_SameCodeOnOtherOrganizer_ReturnsCreated()
    {
        
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, orgB.Id);
        
        var existing = await factory.CreatePromoCodeAsync(orgA.Id);

        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{orgB.Id}/promocodes", NewPromoCode(existing.Code));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Get_CodeOfOtherOrganizer_ReturnsNotFound()
    {
        
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var codeOfA = await factory.CreatePromoCodeAsync(orgA.Id);
        var adminOfB = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, orgB.Id);
        

        var response = await adminOfB.GetAsync($"/api/organizers/{orgB.Id}/promocodes/{codeOfA.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task Create_SameCodeInSameOrganizer_ReturnsConflict()
    {
        var org = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, org.Id);
        var existing = await factory.CreatePromoCodeAsync(org.Id);
        
        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{org.Id}/promocodes", NewPromoCode(existing.Code));


        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
    
    [Fact]
    public async Task Get_OtherOrganizerUrl_ReturnsForbidden()
    {
        var orgA = await factory.CreateOrganizerAsync();
        var orgB = await factory.CreateOrganizerAsync();
        var codeOfA = await factory.CreatePromoCodeAsync(orgA.Id);
        var adminOfB = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, orgB.Id);

        var response = await adminOfB.GetAsync($"/api/organizers/{orgA.Id}/promocodes/{codeOfA.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    
    [Theory]
    [InlineData(0, 30, HttpStatusCode.Created)]      // période normale
    [InlineData(10, 10, HttpStatusCode.BadRequest)]  // fin = début
    [InlineData(30, 0, HttpStatusCode.BadRequest)]   // fin avant début
    public async Task Create_ValidityPeriod_ReturnsExpectedStatus(
        int fromDays, int untilDays, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, org.Id);

        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{org.Id}/promocodes",
            NewPromoCode(TestData.UniqueCode(), fromDays, untilDays));

        Assert.Equal(expected, response.StatusCode);
    }
    
    [Fact]
    public async Task GetAll_Anonymous_ReturnsUnauthorized()
    {
        var org = await factory.CreateOrganizerAsync();

        var response = await _anonymousClient.GetAsync($"/api/organizers/{org.Id}/promocodes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Theory]
    [InlineData(101, HttpStatusCode.BadRequest)]
    [InlineData(0,  HttpStatusCode.BadRequest)]
    [InlineData(1,  HttpStatusCode.Created)]
    [InlineData(100,  HttpStatusCode.Created)]
    public async Task Create_Discount_ReturnsExpectedStatus(int discount, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, org.Id);
        
        var response = await client.PostAsJsonAsync(
            $"/api/organizers/{org.Id}/promocodes",
            NewPromoCode(TestData.UniqueCode(),discount: discount));


        Assert.Equal(expected, response.StatusCode);
    }
    
    [Theory]
    [InlineData(UserRole.Customer)]
    [InlineData(UserRole.OrganizerStaff)]
    [InlineData(UserRole.OrganizerScanner)]
    [InlineData(UserRole.PlatformAdmin)]
    public async Task GetAll_RoleWithoutAccess_ReturnsForbidden(UserRole role)
    {
        var org = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(role, org.Id);

        var response = await client.GetAsync($"/api/organizers/{org.Id}/promocodes");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

}