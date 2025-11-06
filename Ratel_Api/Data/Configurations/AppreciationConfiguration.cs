using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class AppreciationConfiguration : IEntityTypeConfiguration<Appreciation>
    {
        public void Configure(EntityTypeBuilder<Appreciation> builder)
        {
            builder.ToTable("Appreciation");

            builder.HasKey(e => e.ID);

            builder.Property(e => e.AppreciationName)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasData(
                new Appreciation { ID = 1, AppreciationName = " ممتاز" },
                new Appreciation { ID = 2, AppreciationName = "جيد جدا" },
                new Appreciation { ID = 3, AppreciationName = "جيد" },
                new Appreciation { ID = 4, AppreciationName = "مقبول" },
                new Appreciation { ID = 5, AppreciationName = "ضعيف" }

            );
        }
    }
}
