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
        var events = await context.Events.Where(e => e.Status == EventStatus.Published).Select(e =>  EventResponse.FromEntity(e)).ToListAsync();
        return Ok(events);
    }
    
    [AllowAnonymous]
    [HttpGet("{id:long}")]
    public async Task<ActionResult<EventResponse>> GetEvent(long id)
    {
        var e = await context.Events
            .SingleOrDefaultAsync(ev => ev.Id == id && ev.Status == EventStatus.Published);

        if (e is null) return NotFound();

        return Ok(EventResponse.FromEntity(e)) ;
    }

    [HttpPost]
    public async Task<ActionResult<EventResponse>> CreateEvent(CreateEventRequest request)
    {
        var organizerExist = await context.Organizers.AnyAsync(o => o.Id == request.OrganizerId);
        if(!organizerExist) return BadRequest("Organizer not found");

        var ev = request.ToEntity();
        context.Events.Add(ev);
        
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEvent), new { id = ev.Id }, EventResponse.FromEntity(ev));
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<EventResponse>> UpdateEvent(long id, UpdateEventRequest request)
    {

        var ev = await context.Events.FindAsync(id);
        
        if(ev is null ) return NotFound();
        request.ApplyTo(ev);
        
        await context.SaveChangesAsync();
        
        return Ok(EventResponse.FromEntity(ev));
        
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteEvent(long id)
    {
        var ev = await context.Events.FindAsync(id);
        if (ev is null) return NotFound();

        var haveTicketsSold = await context.Tickets.AnyAsync(t => t.TicketCategory.EventId == id);
        if(haveTicketsSold) return Conflict("Tickets have been sold, cancel event instead of deleting it");
        
        context.Events.Remove(ev);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
}