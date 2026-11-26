namespace Core.Domain.Validation
{
    using System.ComponentModel.DataAnnotations;

    public class NotEmptyGuidAttribute : ValidationAttribute
    {
        public NotEmptyGuidAttribute()
        {
            ErrorMessage = "The attribute can't be empty.";
        }

        public override bool IsValid(object? value)
        {
            if (value is Guid guidValue)
            {
                return guidValue != Guid.Empty;
            }
            return false;
        }
    }
}
