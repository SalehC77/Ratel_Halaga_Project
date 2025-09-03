namespace Ratel_Api.Dto.Users
{
    public class UpdateUserDto : AddUserDto
    {
        public string NewPassword { get; set; }
    }
}
