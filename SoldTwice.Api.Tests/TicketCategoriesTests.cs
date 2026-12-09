using System.Net;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class TicketCategoriesTests(ApiFactory factory)
{
    private readonly HttpClient _anonymousClient = factory.CreateClient();

    private static object NewCategory(string name = "Category updated") => new
    {
        name,
        description = "Test",
        price = 25.50m,
        quota = 100,
        salesStart = DateTime.UtcNow.AddDays(1),
        salesEnd = DateTime.UtcNow.AddDays(10)
    };

    [Fact]
    public async Task Get_CategoryOfOtherEvent_ReturnsNotFound()
    {
        var client = await factory.CreateClientAsAsync(UserRole.PlatformAdmin);
        
        var org = await factory.CreateOrganizerAsync();
        var ev1 = await factory.CreateEventAsync(org.Id);
        var ev2 = await factory.CreateEventAsync(org.Id);
        var ev2Tc = await factory.CreateTicketCategoryAsync(ev2.Id);
        
        var ok = await client.GetAsync($"/api/events/{ev2.Id}/ticketcategories/{ev2Tc.Id}");
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        
        var response = await client.GetAsync(
            $"/api/events/{ev1.Id}/ticketcategories/{ev2Tc.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }    
    
    [Theory]
    [InlineData(EventStatus.Published, HttpStatusCode.OK)]
    [InlineData(EventStatus.Draft, HttpStatusCode.NotFound)]
    public async Task Get_Anonymously_DependsOnEventStatus(EventStatus status, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var ev = await factory.CreateEventAsync(org.Id, status);
        var category = await factory.CreateTicketCategoryAsync(ev.Id);

        var listResponse = await _anonymousClient.GetAsync($"/api/events/{ev.Id}/ticketcategories");
        var detailResponse = await _anonymousClient.GetAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}");

        Assert.Equal(expected, listResponse.StatusCode);
        Assert.Equal(expected, detailResponse.StatusCode);
    }
    
    
    [Theory]
    [InlineData(UserRole.OrganizerScanner)]
    [InlineData(UserRole.Customer)]
    [InlineData(UserRole.PlatformAdmin)]
    public async Task Write_ByRoleWithoutAccess_ReturnsForbiddenAndChangesNothing(UserRole role)
    {
        var org = await factory.CreateOrganizerAsync();
        var ev = await factory.CreateEventAsync(org.Id, EventStatus.Published);
        var category = await factory.CreateTicketCategoryAsync(ev.Id);
        var client = await factory.CreateClientAsAsync(role, org.Id);

        var post = await client.PostAsJsonAsync($"/api/events/{ev.Id}/ticketcategories", NewCategory());
        var put = await client.PutAsJsonAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}", NewCategory());
        var delete = await client.DeleteAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        await AssertUnchangedAsync(ev.Id, category);
    }
    
    [Theory]
    [InlineData(EventStatus.Draft, HttpStatusCode.NotFound)]      
    [InlineData(EventStatus.Published, HttpStatusCode.Forbidden)] 
    public async Task Write_OnOtherOrganizerEvent_IsRejectedAndChangesNothing(EventStatus status, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var otherOrg = await factory.CreateOrganizerAsync();
        var ev = await factory.CreateEventAsync(org.Id, status);
        var category = await factory.CreateTicketCategoryAsync(ev.Id);
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, otherOrg.Id);

        var post = await client.PostAsJsonAsync($"/api/events/{ev.Id}/ticketcategories", NewCategory());
        var put = await client.PutAsJsonAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}", NewCategory());
        var delete = await client.DeleteAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}");

        Assert.Equal(expected, post.StatusCode);
        Assert.Equal(expected, put.StatusCode);
        Assert.Equal(expected, delete.StatusCode);
        await AssertUnchangedAsync(ev.Id, category);
    } 
    
    [Theory]
    [InlineData(UserRole.OrganizerAdmin)]
    [InlineData(UserRole.OrganizerStaff)]
    public async Task Write_ByOwnOrganizer_Succeeds(UserRole role)
    {
        var org = await factory.CreateOrganizerAsync();
        var ev = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var category = await factory.CreateTicketCategoryAsync(ev.Id);
        var client = await factory.CreateClientAsAsync(role, org.Id);

        var post = await client.PostAsJsonAsync($"/api/events/{ev.Id}/ticketcategories", NewCategory("Category created"));
        var put = await client.PutAsJsonAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}", NewCategory("Category updated"));

        Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Category updated", (await factory.FindAsync<TicketCategory>(category.Id))!.Name);

        var delete = await client.DeleteAsync($"/api/events/{ev.Id}/ticketcategories/{category.Id}");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Null(await factory.FindAsync<TicketCategory>(category.Id));
        
    }
    
    private async Task AssertUnchangedAsync(long eventId, TicketCategory original)
    {
        var stored = await factory.FindAsync<TicketCategory>(original.Id);
        Assert.NotNull(stored);
        Assert.Equal(original.Name, stored!.Name);

        var admin = await factory.CreateClientAsAsync(UserRole.PlatformAdmin); // voit aussi les brouillons
        var categories = await admin.GetFromJsonAsync<List<TicketCategoryResponse>>($"/api/events/{eventId}/ticketcategories");
        Assert.Single(categories!);
    }
    
}