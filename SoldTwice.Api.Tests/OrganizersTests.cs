using System.Net;
using SoldTwice.Api.Enums;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class OrganizersTests(ApiFactory factory)
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    private static object NewOrganizer() => new
    {
        Name = "Org test",
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    [Fact]
    public async Task GetOrganizers_ReturnsOk()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var response = await client.GetAsync("/api/organizers");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    [Fact]
    public async Task CreateOrganizer_ReturnsOk()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        var response = await client.PostAsJsonAsync($"/api/organizers", NewOrganizer());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}