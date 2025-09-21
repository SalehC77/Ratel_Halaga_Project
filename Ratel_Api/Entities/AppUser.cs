using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class AppUser : IdentityUser
    {
        public bool IsActive { get; set; }

        public int PersonId { get; set; }
        public Person Person { get; set; }

        [MaxLength(10)]
        public string? EmailConfirmationCode { get; set; }

        public DateTime? EmailConfirmationCodeExpiresAt { get; set; }
    }
}
