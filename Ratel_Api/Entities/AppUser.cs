using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class AppUser : IdentityUser
    {
        public bool IsActive { get; set; }
    
        public string? EmailConfirmationCode { get; set; }
        public DateTime? EmailConfirmationCodeExpiresAt { get; set; }
    }
}
