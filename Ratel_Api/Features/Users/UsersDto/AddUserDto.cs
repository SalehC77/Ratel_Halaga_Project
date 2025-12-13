using Ratel_Api.Shared.Helpers;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Users.Users
{

    public class AddUserDto
    {
        [Required(ErrorMessage = "الاسم الرباعي مطلوب")]
        [Display(Name = "الاسم الرباعي")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "الاسم المستخدم مطلوب")]
        [Display(Name = "اسم المستخد")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "رقم الهوية مطلوب")]
        [Display(Name = "رقم الهوية")]
        //[StringLength(10, ErrorMessage = "رقم الهوية يجب أن يكون 10 أرقام")]
        //[RegularExpression(@"^\d{10}$", ErrorMessage = "رقم الهوية غير صحيح")]
        public string NationalId { get; set; }

        [Required(ErrorMessage = "تاريخ الميلاد مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الميلاد")]
        [CustomValidation(typeof(UserValidators), nameof(UserValidators.ValidateBirthDate))]

        public DateTime? BirthDate { get; set; }


        [Required(ErrorMessage = "يرجى اختيار المؤهل العملي")]
        [Display(Name = "المؤهل العلمي")]
        public string Education { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب")]
       // [Phone(ErrorMessage = "يرجى إدخال رقم جوال صحيح")]
        //[Display(Name = "رقم الجوال")]
        //[RegularExpression(@"^07\d{7}$", ErrorMessage = "رقم الجوال يجب أن يبدأ بـ705 ويتكون من 9 أرقام")]

        public string PhoneNumber { get; set; }

        [Display(Name = "الخبرة")]
        public string? Experience { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [Display(Name = "العنوان")]
        public string Address { get; set; }

        [Display(Name = "الدورات")]
        public string? Courses { get; set; }

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "يرجى إدخال بريد إلكتروني صحيح")]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; }

        [Required(ErrorMessage = "يرجى اختيار الحالةالإجتماعية")]
        [Display(Name = "الحالة الاجتماعية")]
        public string MaritalStatus { get; set; }

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "يجب أن تكون كلمة المرور على الأقل {2} وأقصى {1} حروف")]
        [DataType(DataType.Password)]
        //[Display(Name = "كلمة المرور")]
        //[RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d).{6,}$",
            //  ErrorMessage = "كلمة المرور يجب أن تحتوي على حرف كبير، حرف صغير ورقم على الأقل")]
        public string Password { get; set; }

        [Required(ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين")]
        [Display(Name = "تأكيد كلمة المرور")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "مجاز")]
        public bool IsMojaz { get; set; } = false;

        [Required(ErrorMessage = "مقدار الحفظ مطلوب")]
        [Display(Name = "مقدار الحفظ")]
        public string MemorizationLevel { get; set; }

        [Display(Name = "رقم الجواز")]
        public string? PassportNumber { get; set; }

        [Display(Name = "الوظيفة")]
        public string? JobTitle { get; set; }

        [Required(ErrorMessage = "اختيار الدور مطلوب")]
        [Display(Name = "الدور")]
        public List<string> Roles { get; set; } = new List<string>();
    }

}
