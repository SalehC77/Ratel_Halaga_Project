using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class IdentityRoleSeedConfiguration : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.HasData(
                new ApplicationRole
                {
                    Id = 1,
                    Name = "أداري",
                    NormalizedName = "أداري".ToUpper(),
                    ConcurrencyStamp = "1"
                },
                new ApplicationRole
                {
                     Id = 2,
                     Name = "معلم",
                     NormalizedName = "معلم".ToUpper(),
                     ConcurrencyStamp = "2"
                });


        }
    }
}
