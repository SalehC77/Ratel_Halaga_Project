using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Users
{

    public class UpdateUserDto : AddUserDto
    {
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6)]
        [Display(Name = "كلمة المرور الجديدة")]
        public string? NewPassword { get; set; }
    }
}
