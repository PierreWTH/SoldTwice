using System.ComponentModel.DataAnnotations;
using SoldTwice.Api.Models;
using SoldTwice.Api.Validation;

namespace SoldTwice.Api.Dtos;

public record TicketCategoryResponse(
    long Id,
    string Name,
    string? Description,
    decimal Price,
    int Quota,
    DateTime SalesStart,
    DateTime SalesEnd)
{
    public static TicketCategoryResponse FromEntity(TicketCategory tc) =>
        new(tc.Id, tc.Name, tc.Description, tc.Price, tc.Quota, tc.SalesStart, tc.SalesEnd);
}
    
public record CreateTicketCategoryRequest(
    [Required, MaxLength(100)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(typeof(decimal), "0.01", "100000", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)] decimal Price,
    [Range(1, 100000)] int Quota,
    [Required] DateTime SalesStart,
    [Required] DateTime SalesEnd) : IValidatableObject

{
    public TicketCategory ToEntity(long eventId) => new()
    {
        Name = Name,
        Description = Description,
        Price = Price,
        Quota = Quota,
        SalesStart = SalesStart,
        SalesEnd = SalesEnd,
        EventId = eventId,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };
    
    public IEnumerable<ValidationResult> Validate(ValidationContext context) =>
        DateRangeValidator.Validate(SalesStart, SalesEnd, nameof(SalesEnd));
}

public record UpdateTicketCategoryRequest(
    [Required, MaxLength(100)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(typeof(decimal), "0.01", "100000", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)] decimal Price,
    [Range(1, 100000)] int Quota,
    [Required] DateTime SalesStart,
    [Required] DateTime SalesEnd) : IValidatableObject
{
    
    public IEnumerable<ValidationResult> Validate(ValidationContext context) =>
        DateRangeValidator.Validate(SalesStart, SalesEnd, nameof(SalesEnd));
    public void  ApplyTo(TicketCategory tc)
    {
        tc.Name = Name;
        tc.Description = Description;
        tc.Price = Price;
        tc.Quota = Quota;
        tc.SalesStart = SalesStart;
        tc.SalesEnd = SalesEnd;
        tc.UpdatedAt = DateTime.UtcNow;
    }
};


