using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrganizersController(SoldTwiceContext context) : ControllerBase
{
        
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrganizerResponse>>> GetOrganizers()
    {
        var organizers = await context.Organizers.Select(o =>  OrganizerResponse.FromEntity(o)).ToListAsync();
        return Ok(organizers);
    }

    [HttpGet("{id}:long")]
    public async Task<ActionResult<OrganizerResponse>> GetOrganizer(long id)
    {
        var o = await context.Organizers.FindAsync(id);

        if (o is null) return NotFound();

        return Ok(OrganizerResponse.FromEntity(o)) ;
    }

    [HttpPost]
    public async Task<ActionResult<OrganizerResponse>> CreateOrganizer(CreateOrganizerRequest request)
    {
        await SiretExistsAsync(request.Siret);
        
        var o = request.ToEntity();
        context.Organizers.Add(o);
        
        await context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetOrganizer), new { id = o.Id }, OrganizerResponse.FromEntity(o));
    }

    [HttpPut("{id}:long")]
    public async Task<ActionResult<OrganizerResponse>> UpdateOrganizer(long id, UpdateOrganizerRequest request)
    {
        await SiretExistsAsync(request.Siret, id);

        var ev = await context.Organizers.FindAsync(id);
        
        if(ev is null ) return NotFound();
        request.ApplyTo(ev);
        
        await context.SaveChangesAsync();
        
        return Ok(OrganizerResponse.FromEntity(ev));
        
    }

    [HttpDelete("{id}:long")]
    public async Task<IActionResult> DeleteOrganizer(long id)
    {
        var ev = await context.Organizers.FindAsync(id);
        if (ev is null) return NotFound();

        var haveEvents = await context.Events.AnyAsync(e => e.OrganizerId == id);
        if(haveEvents) return Conflict("Organizer has events, he cannot be deleted");
        
        context.Organizers.Remove(ev);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
    private Task<bool> SiretExistsAsync(string? siret, long? excludeId = null) =>
        siret is null
            ? Task.FromResult(false)
            : context.Organizers.AnyAsync(o => o.Siret == siret && o.Id != excludeId);
    
}