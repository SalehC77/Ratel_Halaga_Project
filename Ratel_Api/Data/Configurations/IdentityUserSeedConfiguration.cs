using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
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
                Email = "admin.com",
                NormalizedEmail = "ADMIN.COM",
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
                Email = "user@example.com",
                NormalizedEmail = "USER1@EXAMPLE.COM",
                EmailConfirmed = true,
                SecurityStamp = "SECURITY_STAMP_USER1",
                PersonId = 11
            };

            normalUser.PasswordHash = hasher.HashPassword(normalUser, "User@123");


            builder.HasData(adminUser, normalUser);
        }
    }
}
