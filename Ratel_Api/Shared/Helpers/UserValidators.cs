using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Helpers
{
    public static class UserValidators
    {
        public static ValidationResult? ValidateBirthDate(DateTime? date, ValidationContext context)
        {
            if (date == null) return ValidationResult.Success;
            if (date > DateTime.Now)
                return new ValidationResult("تاريخ الميلاد لا يمكن أن يكون في المستقبل");
            if (date < DateTime.Now.AddYears(-120))
                return new ValidationResult("تاريخ الميلاد غير منطقي");
            return ValidationResult.Success;
        }
    }
}
