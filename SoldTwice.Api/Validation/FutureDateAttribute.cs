using System.ComponentModel.DataAnnotations;

namespace SoldTwice.Api.Validation;

public class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute() : base("The date must be in the future.") { }

    public override bool IsValid(object? value) =>
        value is DateTime date && date > DateTime.UtcNow;
}