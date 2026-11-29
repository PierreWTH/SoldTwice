using System.Net;

namespace SoldTwice.Api.Tests;

public class OrganizersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetOrganizers_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/Organizers");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}