using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Controllers;

[ApiController]
[Route("api/events/{eventId:long}/ticketcategories")]
public class TicketCategoriesController(SoldTwiceContext context) : ControllerBase
{
    [AllowAnonymous]    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketCategoryResponse>>> GetTicketCategories(long eventId)
    {
        
        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == eventId);
        
        if (ev is null) return NotFound(); 
        
        var ticketCategories = await context.TicketCategories
            .Where(c => c.EventId == ev.Id)
            .Select(c => TicketCategoryResponse.FromEntity(c))
            .ToListAsync();

        return Ok(ticketCategories);
    }

    [AllowAnonymous]    
    [HttpGet("{id:long}")]
    public async Task<ActionResult<TicketCategoryResponse>> GetTicketCategory(long eventId, long id)
    {
        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == eventId);
        
        if (ev is null) return NotFound(); 
        
        var tc = await context.TicketCategories
            .SingleOrDefaultAsync(c => c.Id == id && c.EventId == ev.Id);
        
        if (tc is null) return NotFound();
            
        return Ok(TicketCategoryResponse.FromEntity(tc)) ;
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpPost]
    public async Task<ActionResult<TicketCategoryResponse>> CreateTicketCategory(long eventId, CreateTicketCategoryRequest request)
    {
        var ev =  await context.Events.VisibleTo(User).SingleOrDefaultAsync(t => t.Id == eventId);
        
        if(ev is null) return NotFound();
        
        if(!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        if(request.SalesEnd > ev.Date) return BadRequest("Sales must end before the event"); 
        
        var tc = request.ToEntity(eventId);
        context.TicketCategories.Add(tc);
        
        await context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetTicketCategory), new { eventId, id = tc.Id }, TicketCategoryResponse.FromEntity(tc)); 
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpPut("{id:long}")]
    public async Task<ActionResult<TicketCategoryResponse>> UpdateTicketCategory(long eventId, long id, UpdateTicketCategoryRequest request)
    {
        
        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == eventId);
        if (ev is null) return NotFound();

        if (!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        var tc = await context.TicketCategories
            .SingleOrDefaultAsync(c => c.Id == id && c.EventId == ev.Id);
        
        if(tc is null ) return NotFound();
        
        if (request.SalesEnd > ev.Date) return BadRequest("Sales must end before the event.");

        var sold = await context.Tickets.CountAsync(t => t.TicketCategoryId == id);
        if (request.Quota < sold) return Conflict("Quota cannot be lower than the number of tickets sold.");
        
        request.ApplyTo(tc);
        await context.SaveChangesAsync();
        
        return Ok(TicketCategoryResponse.FromEntity(tc));
        
    }

    [Authorize(Policy = "OrganizerManager")]
    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteTicketCategory(long eventId, long id)
    {
        var ev = await context.Events
            .VisibleTo(User)
            .SingleOrDefaultAsync(e => e.Id == eventId);
        if (ev is null) return NotFound();
        
        if (!User.BelongsTo(ev.OrganizerId)) return Forbid();
        
        var tc = await context.TicketCategories
            .SingleOrDefaultAsync(c => c.Id == id && c.EventId == ev.Id);
        
        if (tc is null) return NotFound();
        if (await context.Tickets.AnyAsync(t => t.TicketCategoryId == id))
            return Conflict("Cannot delete a ticket category with sold tickets");
        
        context.TicketCategories.Remove(tc);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
}