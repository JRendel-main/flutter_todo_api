using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Todo.Application.Shared.Validation
{
    public class NotEmptyOrWhitespaceEnum : ValidationAttribute
    {
        public string DependentProperty { get; }
        public object DependentValue { get; }

        public NotEmptyOrWhitespaceEnum(string dependentProperty, object dependentValue)
        {
            DependentProperty = dependentProperty;
            DependentValue = dependentValue;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            PropertyInfo? dependentPropertyInfo = validationContext.ObjectType.GetProperty(DependentProperty);
            if (dependentPropertyInfo == null)
            {
                return new ValidationResult($"Unknown property: {DependentProperty}");
            }

            var dependentPropertyValue = dependentPropertyInfo.GetValue(validationContext.ObjectInstance);

            if (dependentPropertyValue != null && dependentPropertyValue.Equals(DependentValue))
            {
                if (value is not string str || string.IsNullOrWhiteSpace(str))
                {
                    return new ValidationResult(ErrorMessage ?? "Invalid Request");
                }
            }

            return ValidationResult.Success;
        }
    }
}