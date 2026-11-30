using System.ComponentModel.DataAnnotations;

namespace SoldTwice.Api.Validation;

public class SiretAttribute : ValidationAttribute
{
    public SiretAttribute() : base("The SIRET must contain exactly 14 digits.") { }

    public override bool IsValid(object? value) =>
        value is null || value is string s && s.Length == 14 && s.All(char.IsAsciiDigit);
}