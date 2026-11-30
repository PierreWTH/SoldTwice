using System.Net;
using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Tests;

public class EventsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object NewEvent(long organizerId) => new
    {
        Name = "Event test",
        Location = "Paris",
        Date = DateTime.UtcNow.AddMonths(1),
        Status = EventStatus.Draft,
        OrganizerId = organizerId,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    [Fact]
    public async Task GetEvents_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task CreateEvents_ReturnsOk()
    {
        var organizer = factory.CreateOrganizerAsync();
        
        var response = await _client.PostAsJsonAsync($"/api/events", NewEvent(organizer.Id));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}