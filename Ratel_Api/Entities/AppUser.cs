using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; }=null!;
        public string? NationalId { get; set; }
        public DateTime BirthDate { get; set; }
        public string Education { get; set; }=null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Experience { get; set; }
        public string Address { get; set; } = null!;
        public string? Courses { get; set; }
        public string MaritalStatus { get; set; } = null!;
        public string MemorizationLevel { get; set; } = null!;
        public string? PassportNumber { get; set; }
        public string? JobTitle { get; set; }
        public bool? IsIjazah { get; set; }
        public string EmailConfirmationCode { get; internal set; }
        public DateTime? EmailConfirmationCodeExpiresAt { get; internal set; }
    }

}
