namespace Ratel_Api.Dto.Users
{
    public class GetUserDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; }
        public string Address { get; set; }
        public bool IsMojaz { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public TeacherDto? Teacher { get; set; }

    }
}
