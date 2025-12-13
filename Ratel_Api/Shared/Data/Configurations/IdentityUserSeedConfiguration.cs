using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class IdentityUserSeedConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            var hasher = new PasswordHasher<AppUser>();

            var adminUser = new AppUser
            {
                Id = 1,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@gmail.com",
                NormalizedEmail = "ADMIN@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "SECURITY_STAMP_ADMIN",
                PersonId = 10
            };

            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");


            var normalUser = new AppUser
            {
                Id = 2,
                UserName = "user",
                NormalizedUserName = "USER1",
                Email = "user@gmail.com",
                NormalizedEmail = "USER@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "SECURITY_STAMP_USER1",
                PersonId = 11,
                TeacherId = 1

            };

            normalUser.PasswordHash = hasher.HashPassword(normalUser, "User@123");


            builder.HasData(adminUser, normalUser);
        }
    }
}
