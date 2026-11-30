using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoldTwice.Api.Data;
using SoldTwice.Api.Dtos;
using SoldTwice.Api.Models;

namespace SoldTwice.Api.Controllers;

[ApiController]
[Route("api/organizers/{organizerId:long}/[controller]")]
public class PromoCodesController(SoldTwiceContext context) : ControllerBase
{
        
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PromoCodeResponse>>> GetPromoCodes(long organizerId)
    {
        if(!await OrganizerExistsAsync(organizerId)) return NotFound();
        
        var promoCodes = await context.PromoCodes
            .Where(p => p.OrganizerId == organizerId)
            .Select(p => PromoCodeResponse.FromEntity(p))
            .ToListAsync();
        
        return Ok(promoCodes);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<PromoCodeResponse>> GetPromoCode(long organizerId, long id)
    {
        var pc = await context.PromoCodes
            .SingleOrDefaultAsync(p => p.Id == id && p.OrganizerId == organizerId);
        if (pc is null) return NotFound();
            
        return Ok(PromoCodeResponse.FromEntity(pc)) ;
    }

    [HttpPost]
    public async Task<ActionResult<PromoCodeResponse>> CreatePromoCode(long organizerId, CreatePromoCodeRequest request)
    {
        if(!await OrganizerExistsAsync(organizerId)) return NotFound();
        
        var code = request.Code.ToUpperInvariant();
        
        if (await context.PromoCodes.AnyAsync(p => p.OrganizerId == organizerId && p.Code == code))
            return Conflict("This promo code already exists for this organizer.");
        
        var pc = request.ToEntity(organizerId);
        context.PromoCodes.Add(pc);
        
        await context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetPromoCode), new { organizerId, id = pc.Id }, PromoCodeResponse.FromEntity(pc)); 
    }

    [HttpPut("{id:long}")]
    public async Task<ActionResult<PromoCodeResponse>> UpdatePromoCode(long organizerId, long id, UpdatePromoCodeRequest request)
    {
        var pc = await context.PromoCodes
            .SingleOrDefaultAsync(p => p.Id == id && p.OrganizerId == organizerId);
        
        if(pc is null ) return NotFound();
        if (request.MaxUses < pc.UsesCount) return Conflict("MaxUses can't be lower than the current UsesCount");
        
        request.ApplyTo(pc);
        await context.SaveChangesAsync();
        
        return Ok(PromoCodeResponse.FromEntity(pc));
        
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> DeletePromoCode(long organizerId, long id)
    {
        var pc = await context.PromoCodes
            .SingleOrDefaultAsync(p => p.Id == id && p.OrganizerId == organizerId);
        
        if (pc is null) return NotFound();
        if (pc.UsesCount > 0) return Conflict("Cannot delete this promo code because it has been already used");

        context.PromoCodes.Remove(pc);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
    
    private Task<bool> OrganizerExistsAsync(long organizerId) =>
        context.Organizers.AnyAsync(o => o.Id == organizerId);
    
}