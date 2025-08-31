using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Student
{
    public class NewParentDto
    {
        [Required]
        public string Name { get; set; }

        [RegularExpression(@"^7\d{8}$", ErrorMessage = "رقم الجوال يجب أن يتكون من 9 أرقام ويبدأ بـ 7")]
        public string? MobileNumber { get; set; }

        [RegularExpression(@"^3\d{5}$", ErrorMessage = "رقم الهاتف يجب أن يحتوي على 6 أرقام ويبدأ بـ 3")]
        public string? PhoneNumber { get; set; }
    }
}
