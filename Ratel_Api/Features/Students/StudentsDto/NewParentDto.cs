using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.StudentsDto
{
    public class NewParentDto
    {
        [Required]
        public string Name { get; set; }


        [RegularExpression(@"^3\d{5}$", ErrorMessage = "رقم الهاتف يجب أن يحتوي على 6 أرقام ويبدأ بـ 3")]
        public string? PhoneNumber { get; set; }
    }
}
