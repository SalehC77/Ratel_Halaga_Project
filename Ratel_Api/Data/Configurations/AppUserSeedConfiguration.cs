//using Ratel_Api.Entities;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using Microsoft.EntityFrameworkCore;

//namespace Ratel_Api.Data.Configurations
//{
//    public class AppUserSeedConfiguration : IEntityTypeConfiguration<AppUser>
//    {
//        public void Configure(EntityTypeBuilder<AppUser> builder)
//        {
//            var adminUserId = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa";

//            var adminUser = new AppUser
//            {
//                Id = adminUserId,
//                UserName = "Admin",
//                NormalizedUserName = "ADMIN",
//                Email = "admin@example.com",
//                NormalizedEmail = "ADMIN@EXAMPLE.COM",
//                EmailConfirmed = true,
//                PhoneNumber = "777777777",
//                EmailConfirmationCode = "DEFAULT-CODE",
//                PhoneNumberConfirmed = true,
//                PasswordHash = new PasswordHasher<AppUser>().HashPassword(null, "Admin@123"),
//                SecurityStamp = "00000000-0000-0000-0000-000000000000",

//                FullName = "مشرف النظام",
//                NationalId = "1234567890",
//                BirthDate = new DateTime(1990, 1, 1),
//                Education = "بكالوريوس",
//                Experience = "5 سنوات",
//                Address = "اليمن - صنعاء",
//                Courses = "دورة إدارة النظام",
//                MaritalStatus = "أعزب",
//                MemorizationLevel = "10 أجزاء",
//                PassportNumber = "P1234567",
//                JobTitle = "مدير النظام"
//            };

//            builder.HasData(adminUser);
//        }

//    }
//}
