using System.Net;
using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class EventsTests(ApiFactory factory)
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    
    private static object NewEvent(long organizerId, DateTime date) => new
    {
        Name = "Event test",
        Location = "Paris",
        date,
        Status = EventStatus.Draft,
        organizerId,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    [Fact]
    public async Task GetEvents_ReturnsOk()
    {
        var response = await _anonymousClient.GetAsync("/api/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task CreateEvents_ReturnsOk()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var organizer = factory.CreateOrganizerAsync();
        
        var response = await client.PostAsJsonAsync($"/api/events", NewEvent(organizer.Id,  DateTime.UtcNow.AddMonths(1)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _anonymousClient.PostAsJsonAsync("/api/events", new { name = "Test" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    [Theory]
    [InlineData(-1, HttpStatusCode.BadRequest)]   // hier
    [InlineData(0, HttpStatusCode.BadRequest)]    // maintenant
    [InlineData(30, HttpStatusCode.Created)]      // dans 30 jours
    public async Task Create_EventDate_ReturnsExpectedStatus(int daysFromNow, HttpStatusCode expected)
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var org = await factory.CreateOrganizerAsync();

        var response = await client.PostAsJsonAsync(
            "/api/events", NewEvent(org.Id, DateTime.UtcNow.AddDays(daysFromNow)));

        Assert.Equal(expected, response.StatusCode);
    }
}