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
        
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TicketCategoryResponse>>> GetTicketCategories(long eventId)
    {
        if(!await EventExistsAsync(eventId)) return NotFound();
        
        var ticketCategories = await context.TicketCategories
            .Where(t => t.EventId == eventId)
            .Select(p => TicketCategoryResponse.FromEntity(p))
            .ToListAsync();
        
        return Ok(ticketCategories);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<TicketCategoryResponse>> GetTicketCategory(long eventId, long id)
    {
        var tc = await context.TicketCategories
            .SingleOrDefaultAsync(p => p.Id == id && p.EventId == eventId);
        
        if (tc is null) return NotFound();
            
        return Ok(TicketCategoryResponse.FromEntity(tc)) ;
    }

    [HttpPost]
    public async Task<ActionResult<TicketCategoryResponse>> CreateTicketCategory(long eventId, CreateTicketCategoryRequest request)
    {
        var ev =  await context.Events.FirstOrDefaultAsync(t => t.Id == eventId);
        
        if(ev is null) return NotFound();
        
        if(request.SalesEnd > ev.Date) return BadRequest("Sales must end before the event"); 
        
        var tc = request.ToEntity(eventId);
        context.TicketCategories.Add(tc);
        
        await context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetTicketCategory), new { eventId, id = tc.Id }, TicketCategoryResponse.FromEntity(tc)); 
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<TicketCategoryResponse>> UpdateTicketCategory(long eventId, long id, UpdateTicketCategoryRequest request)
    {
        var tc = await context.TicketCategories
            .Include(c => c.Event)
            .SingleOrDefaultAsync(c => c.Id == id && c.EventId == eventId);
        
        if(tc is null ) return NotFound();
        
        if (request.SalesEnd > tc.Event.Date) return BadRequest("Sales must end before the event.");

        var sold = await context.Tickets.CountAsync(t => t.TicketCategoryId == id);
        if (request.Quota < sold) return Conflict("Quota cannot be lower than the number of tickets sold.");
        
        request.ApplyTo(tc);
        await context.SaveChangesAsync();
        
        return Ok(TicketCategoryResponse.FromEntity(tc));
        
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeleteTicketCategory(long eventId, long id)
    {
        var tc = await context.TicketCategories
            .SingleOrDefaultAsync(c => c.Id == id && c.EventId == eventId);
        
        if (tc is null) return NotFound();
        if (await context.Tickets.AnyAsync(t => t.TicketCategoryId == id))
            return Conflict("Cant delete Ticket Category if tickets have been sold");
        
        context.TicketCategories.Remove(tc);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
    private Task<bool> EventExistsAsync(long eventId) =>
        context.Events.AnyAsync(o => o.Id == eventId);
    
}