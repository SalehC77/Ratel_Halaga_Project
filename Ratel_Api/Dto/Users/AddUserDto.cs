namespace Ratel_Api.Dto.Users
{
    public class AddUserDto
    {
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public string Education { get; set; }
        public string PhoneNumber { get; set; }
        public string Experience { get; set; }
        public string Address { get; set; }
        public string Courses { get; set; }
        public string Email { get; set; }
        public string MaritalStatus { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string MemorizationLevel { get; set; }
        public string PassportNumber { get; set; }
        public string JobTitle { get; set; }
        public bool IsIjazah { get; set; }
        public string SelectedRole { get; set; }
    }
}
