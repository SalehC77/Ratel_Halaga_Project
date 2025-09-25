using Ratel_Api.Entities;

namespace Ratel_Api.Dto.Users;
public class UserDetailsDto : ReturnUserDto
{
    public string Address { get; set; }
    public bool IsMojaz { get; set; }
    public string NationalId { get; set; }
    public string MaritalStatus { get; set; }
    public string Education { get; set; }
    public string JobTitle { get; set; }
    public string MemorizationLevel { get; set; }
    public string PassportNumber { get; set; }
    public TeacherDto Teacher { get; set; } = new TeacherDto();
}

