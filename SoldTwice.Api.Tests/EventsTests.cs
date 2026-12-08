using System.Net;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Tests;

[Collection(ApiCollection.Name)]
public class EventsTests(ApiFactory factory)
{
    
    private readonly HttpClient _anonymousClient = factory.CreateClient();
    
    private static object NewEvent(int daysFromNow = 30) => new
    {
        name = "Event test",
        location = "Paris",
        description = "Test description",
        date = DateTime.UtcNow.AddDays(daysFromNow),
    };
    
    [Fact]
    public async Task GetEvents_ReturnsOk()
    {
        var response = await _anonymousClient.GetAsync("/api/events");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
    
    
    [Fact]
    public async Task Create_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _anonymousClient.PostAsJsonAsync("/api/events", NewEvent());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
    
    
    [Theory]
    [InlineData(-1, HttpStatusCode.BadRequest)]   // hier
    [InlineData(0, HttpStatusCode.BadRequest)]    // maintenant
    [InlineData(30, HttpStatusCode.Created)]      // dans 30 jours
    public async Task Create_EventDate_ReturnsExpectedStatus(int daysFromNow, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, org.Id);
        
        var response = await client.PostAsJsonAsync(
            "/api/events", NewEvent(daysFromNow));

        Assert.Equal(expected, response.StatusCode);
    }
    
    [Theory]
    [InlineData(UserRole.OrganizerStaff, true, HttpStatusCode.OK)]        // staff de l'organisateur
    [InlineData(UserRole.OrganizerAdmin, true, HttpStatusCode.OK)]        // admin de l'organisateur
    [InlineData(UserRole.OrganizerScanner, true, HttpStatusCode.NotFound)] // scanner de l'organisateur
    [InlineData(UserRole.OrganizerStaff, false, HttpStatusCode.NotFound)] // staff d'un autre organisateur
    [InlineData(UserRole.Customer, false, HttpStatusCode.NotFound)]
    [InlineData(UserRole.PlatformAdmin, false, HttpStatusCode.OK)]
    public async Task GetDraft_ByRole_ReturnsExpectedStatus(
        UserRole role, bool sameOrganizer, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var otherOrg = await factory.CreateOrganizerAsync();
        var draft = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var client = await factory.CreateClientAsAsync(role, sameOrganizer ? org.Id : otherOrg.Id);

        var response = await client.GetAsync($"/api/events/{draft.Id}");

        Assert.Equal(expected, response.StatusCode);
    }
    
    [Theory]
    [InlineData(UserRole.OrganizerStaff, HttpStatusCode.Created)]
    [InlineData(UserRole.OrganizerAdmin, HttpStatusCode.Created)]
    [InlineData(UserRole.OrganizerScanner, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.Customer, HttpStatusCode.Forbidden)]
    [InlineData(UserRole.PlatformAdmin, HttpStatusCode.Forbidden)]
    public async Task Create_ByRole_ReturnsExpectedStatus(UserRole role, HttpStatusCode expected)
    {
        var org = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(role, org.Id);

        var response = await client.PostAsJsonAsync("/api/events", NewEvent());

        Assert.Equal(expected, response.StatusCode);
    }
    
    [Theory]
    [InlineData(true, HttpStatusCode.OK, HttpStatusCode.NoContent)]
    [InlineData(false, HttpStatusCode.NotFound, HttpStatusCode.NotFound)]
    public async Task UpdateAndDelete_BySameOrOtherOrganizer_ReturnsExpectedStatus(bool sameOrganizer, HttpStatusCode expectedPut, HttpStatusCode expectedDelete)
    {
        
        var org = await factory.CreateOrganizerAsync();
        var otherOrg = await factory.CreateOrganizerAsync();
        var e = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, sameOrganizer ? org.Id : otherOrg.Id);
        
        var putResponse = await client.PutAsJsonAsync($"/api/events/{e.Id}", NewEvent());
        var deleteResponse = await client.DeleteAsync($"/api/events/{e.Id}");
        
        Assert.Equal(expectedPut, putResponse.StatusCode);
        Assert.Equal(expectedDelete, deleteResponse.StatusCode);
        
        if (!sameOrganizer)
        {
            var unchanged = await factory.FindAsync<Event>(e.Id);
            Assert.NotNull(unchanged);              // pas supprimé
            Assert.Equal(e.Name, unchanged!.Name);  // pas modifié
        }

        
    }
    
    [Fact]
    public async Task Create_WithOrganizerAndStatusInBody_UsesTokenOrganizerAndDraft()
    {
        var org = await factory.CreateOrganizerAsync();
        var otherOrg = await factory.CreateOrganizerAsync();
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerStaff, org.Id);

        var response = await client.PostAsJsonAsync("/api/events", new
        {
            name = "Event test",
            location = "Paris",
            date = DateTime.UtcNow.AddDays(30),
            organizerId = otherOrg.Id,
            status = "Published"
        });
        var ev = await response.Content.ReadFromJsonAsync<EventResponse>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(org.Id, ev!.OrganizerId);
        Assert.Equal(EventStatus.Draft, ev.Status);
    }
    
    [Fact]
    public async Task Get_DraftAndPublishedEventAnonymously_ReturnsExpectedStatus()
    {
        var org = await factory.CreateOrganizerAsync();
        var draftEvent = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var publishedEvent = await factory.CreateEventAsync(org.Id, status: EventStatus.Published);
        

        var draftResponse = await _anonymousClient.GetAsync($"/api/events/{draftEvent.Id}");
        var publishedResponse = await _anonymousClient.GetAsync($"/api/events/{publishedEvent.Id}");
        
        Assert.Equal(HttpStatusCode.NotFound, draftResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, publishedResponse.StatusCode);
        
    } 
    
    [Theory]
    [InlineData(UserRole.OrganizerAdmin)]
    [InlineData(UserRole.OrganizerStaff)]
    public async Task Publish_Event_ReturnsNoContentAndPublish(UserRole role)
    {
        var org = await factory.CreateOrganizerAsync();
        var draftEvent = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var client = await factory.CreateClientAsAsync(role, org.Id);

        var response = await client.PostAsync($"/api/events/{draftEvent.Id}/publish", null);
        
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        
        var updatedEvent = await factory.FindAsync<Event>(draftEvent.Id);
        
        Assert.Equal(EventStatus.Published, updatedEvent!.Status);
        
    } 
    
    [Fact]
    public async Task Publish_OtherOrganizerDraft_ReturnsNotFoundAndStaysDraft()
    {
        var org = await factory.CreateOrganizerAsync();
        var otherOrg = await factory.CreateOrganizerAsync();
        
        var draftEvent = await factory.CreateEventAsync(org.Id, EventStatus.Draft);
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, otherOrg.Id);

        var response = await client.PostAsync($"/api/events/{draftEvent.Id}/publish", null);
        
        var notUpdatedEvent = await factory.FindAsync<Event>(draftEvent.Id);
        
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(EventStatus.Draft, notUpdatedEvent!.Status);
        
    }

    [Fact]
    public async Task Publish_AlreadyPublished_ReturnsConflict()
    {
        var org = await factory.CreateOrganizerAsync();
        
        var publishedEvent = await factory.CreateEventAsync(org.Id, EventStatus.Published);
        var client = await factory.CreateClientAsAsync(UserRole.OrganizerAdmin, org.Id);

        var response = await client.PostAsync($"/api/events/{publishedEvent.Id}/publish", null);
        
        var notUpdatedEvent = await factory.FindAsync<Event>(publishedEvent.Id);
        
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(EventStatus.Published, notUpdatedEvent!.Status); 
    }

    [Theory]
    [InlineData(UserRole.OrganizerScanner)]
    [InlineData(UserRole.Customer)]
    public async Task Publish_ByRoleWithoutAccess_ReturnsForbidden(UserRole role)
    {
        var org = await factory.CreateOrganizerAsync();
        
        var client = await factory.CreateClientAsAsync(role, role == UserRole.OrganizerScanner ? org.Id : null);
        var draftEvent = await factory.CreateEventAsync(org.Id, EventStatus.Draft);

        var response = await client.PostAsync($"/api/events/{draftEvent.Id}/publish",  null);
        
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        
        var notUpdatedEvent = await factory.FindAsync<Event>(draftEvent.Id);
        
        Assert.Equal(EventStatus.Draft, notUpdatedEvent!.Status); 
        
    }
    
}