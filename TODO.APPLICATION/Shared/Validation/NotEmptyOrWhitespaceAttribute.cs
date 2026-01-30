using System.ComponentModel.DataAnnotations;

namespace Todo.Application.Shared.Validation
{
    public class NotEmptyOrWhitespaceAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is string str && string.IsNullOrWhiteSpace(str))
            {
                return new ValidationResult($"Invalid Request");
            }
            return ValidationResult.Success;
        }
    }
}