using System.Net;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class OrganizersTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object NewOrganizer() => new
    {
        Name = "Org test",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    [Fact]
    public async Task GetOrganizers_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/organizers");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task CreateOrganizer_ReturnsOk()
    {
        var response = await _client.PostAsJsonAsync($"/api/organizers", NewOrganizer());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}