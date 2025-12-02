using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Custom_Attributes
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var email = value?.ToString();
            var whitelist = new List<string> { "@gmail.com", "@yahoo.com" };
            if (email == "test@gmail.com")
            {
                return new ValidationResult("Email already exists.");
            }
            bool isAllowed = whitelist.Any(domain => email.EndsWith(domain, StringComparison.OrdinalIgnoreCase));
            if (!isAllowed)
            {
                return new ValidationResult("Only @gmail.com and @yahoo.com emails are allowed.");
            }
            return ValidationResult.Success;
        }
    }
}
