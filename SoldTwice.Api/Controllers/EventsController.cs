using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Enums;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(SoldTwiceContext context) : ControllerBase
{
    [AllowAnonymous]    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventResponse>>> GetEvents()
    {
        var events = await context.Events.VisibleTo(User)
            .Select(e => EventResponse.FromEntity(e))
            .ToListAsync();

        return Ok(events);
    }
    
    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EventResponse>> GetEvent(long id)
    {
        var response = await context.Events.VisibleTo(User)
            .Where(e => e.Id == id)
            .Select(e => EventResponse.FromEntity(e))
            .FirstOrDefaultAsync();
        
        if(response == null) return NotFound();

        return Ok(response) ;
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpPost]
    public async Task<ActionResult<EventResponse>> CreateEvent(CreateEventRequest request)
    {
        if (User.GetOrganizerId() is not { } organizerId) return Forbid();
        
        var organizerExist = await context.Organizers.AnyAsync(o => o.Id == organizerId);
        if(!organizerExist) return BadRequest("Organizer not found");

        var ev = request.ToEntity(organizerId);
        
        context.Events.Add(ev);
        
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEvent), new { id = ev.Id }, EventResponse.FromEntity(ev));
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult<EventResponse>> UpdateEvent(long id, UpdateEventRequest request)
    {

        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == id);
        if(ev is null ) return NotFound();
        
        if(!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        request.ApplyTo(ev);
        
        await context.SaveChangesAsync();
        
        return Ok(EventResponse.FromEntity(ev));
        
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteEvent(long id)
    {
        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == id);
        if (ev is null) return NotFound();

        if(!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        var haveTicketsSold = await context.Tickets.AnyAsync(t => t.TicketCategory.EventId == id);
        if(haveTicketsSold) return Conflict("Tickets have been sold, cancel event instead of deleting it");
        
        context.Events.Remove(ev);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
    [HttpPost("{id:long}/publish")]
    [Authorize(Policy = "OrganizerManager")]
    public async Task<IActionResult> PublishEvent(long id)
    {
        var ev = await context.Events.VisibleTo(User).SingleOrDefaultAsync(e => e.Id == id);
        if (ev is null) return NotFound();
        
        if(!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        if(ev.Status != EventStatus.Draft) return Conflict("Event has already been published");
        
        ev.Status = EventStatus.Published;
        ev.UpdatedAt = DateTime.UtcNow;
        
        await context.SaveChangesAsync();
        
        return NoContent();
    }
}