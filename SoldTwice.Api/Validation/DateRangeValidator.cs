using System.ComponentModel.DataAnnotations;

public static class DateRangeValidator
{
    public static IEnumerable<ValidationResult> Validate(DateTime start, DateTime end, string endFieldName)
    {
        if (end <= start)
            yield return new ValidationResult($"{endFieldName} must be after the start date.", [endFieldName]);
    }
}