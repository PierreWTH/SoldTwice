using System.Net;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class TicketCategoriesTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    private static object NewTicketCategory() => new
    {
        name = "Carré or",
        price = 20.00,
        quota = 100,
        salesStart = DateTime.UtcNow,
        salesEnd = DateTime.UtcNow.AddDays(7)
    };
    
    [Fact]
    public async Task Create_ValidTicketCategory_ReturnsCreated()
    {
        var org = await factory.CreateOrganizerAsync();
        var ev = await factory.CreateEventAsync(org.Id);
        
        var response = await _client.PostAsJsonAsync(
            $"/api/events/{ev.Id}/ticketcategories", NewTicketCategory());
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
    
    [Fact]
    public async Task Get_CategoryOfOtherEvent_ReturnsNotFound()
    {
        var org = await factory.CreateOrganizerAsync();
        var ev1 = await factory.CreateEventAsync(org.Id);
        var ev2 = await factory.CreateEventAsync(org.Id);
        var ev2Tc = await factory.CreateTicketCategoryAsync(ev2.Id);
        
        var ok = await _client.GetAsync($"/api/events/{ev2.Id}/ticketcategories/{ev2Tc.Id}");
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        
        var response = await _client.GetAsync(
            $"/api/events/{ev1.Id}/ticketcategories/{ev2Tc.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }    
    
    
}