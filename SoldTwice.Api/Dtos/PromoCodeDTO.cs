using System.ComponentModel.DataAnnotations;
using SoldTwice.Api.Models;
using SoldTwice.Api.Validation;

namespace SoldTwice.Api.Dtos;

public record PromoCodeResponse(
    long Id,
    string Code,
    decimal DiscountPercent,
    int MaxUses,
    int UsesCount,
    DateTime ValidFrom,
    DateTime ValidUntil,
    long OrganizerId)
{
    public static PromoCodeResponse FromEntity(PromoCode pc) =>
        new(pc.Id, pc.Code, pc.DiscountPercent, pc.MaxUses, pc.UsesCount, pc.ValidFrom, pc.ValidUntil, pc.OrganizerId);
}
    
public record CreatePromoCodeRequest(
    [Required, MaxLength(50)] string Code,
    [Required, Range(1,100)] decimal DiscountPercent,
    [Range(1,100000)] int MaxUses,
    [Required] DateTime ValidFrom,
    [Required] DateTime ValidUntil)
    

{
    public PromoCode ToEntity(long organizerId) => new()
    {
        Code = Code.ToUpperInvariant(),
        DiscountPercent =  DiscountPercent,
        MaxUses = MaxUses,
        ValidFrom = ValidFrom,
        ValidUntil = ValidUntil,
        UsesCount = 0,
        OrganizerId = organizerId,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
}

public record UpdatePromoCodeRequest(
    [Required, MaxLength(200)] string Code,
    [Required] decimal DiscountPercent,
    [Range(1,100000)] int MaxUses,
    [Required] DateTime ValidFrom,
    [Required] DateTime ValidUntil
    )
{
    public void  ApplyTo(PromoCode pc)
    {
        pc.Code = Code;
        pc.DiscountPercent = DiscountPercent;
        pc.MaxUses = MaxUses;
        pc.ValidFrom = ValidFrom;
        pc.ValidUntil = ValidUntil;
        pc.UpdatedAt = DateTime.UtcNow;
    }
};