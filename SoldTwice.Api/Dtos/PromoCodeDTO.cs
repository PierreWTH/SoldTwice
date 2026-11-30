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
    [Required, RegularExpression(@"^[A-Za-z0-9_-]{4,50}$",
         ErrorMessage = "The code must contain 4 to 50 letters, digits, dashes or underscores.")]
    string Code,
    [Required, Range(1,100)] decimal DiscountPercent,
    [Range(1,100000)] int MaxUses,
    [Required] DateTime ValidFrom,
    [Required] DateTime ValidUntil) : IValidatableObject
    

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
    
    public IEnumerable<ValidationResult> Validate(ValidationContext context) =>
        DateRangeValidator.Validate(ValidFrom, ValidUntil, nameof(ValidUntil));
}

public record UpdatePromoCodeRequest(
    [Required, Range(1,100)] decimal DiscountPercent,
    [Range(1,100000)] int MaxUses,
    [Required] DateTime ValidFrom,
    [Required] DateTime ValidUntil
    ) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context) =>
        DateRangeValidator.Validate(ValidFrom, ValidUntil, nameof(ValidUntil));
    
    public void  ApplyTo(PromoCode pc)
    {
        pc.DiscountPercent = DiscountPercent;
        pc.MaxUses = MaxUses;
        pc.ValidFrom = ValidFrom;
        pc.ValidUntil = ValidUntil;
        pc.UpdatedAt = DateTime.UtcNow;
    }
};