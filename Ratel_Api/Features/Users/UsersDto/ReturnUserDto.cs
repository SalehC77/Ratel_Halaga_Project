namespace Ratel_Api.Features.Users.Users
{
    public class ReturnUserDto 
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? TeacherId { get; set; }
        public string UserName { get; set; }

        public string? AmountOfMemorization { get; set; } = null!;
        public List<string> Roles { get; set; } = new List<string>();
    }

}
