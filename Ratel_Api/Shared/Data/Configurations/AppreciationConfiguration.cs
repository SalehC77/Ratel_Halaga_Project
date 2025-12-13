using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class AppreciationConfiguration : IEntityTypeConfiguration<Appreciation>
    {
        public void Configure(EntityTypeBuilder<Appreciation> builder)
        {
            builder.ToTable("Appreciation");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.AppreciationName)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasData(
                new Appreciation { Id = 1, AppreciationName = " ممتاز" },
                new Appreciation { Id = 2, AppreciationName = "جيد جدا" },
                new Appreciation { Id = 3, AppreciationName = "جيد" },
                new Appreciation { Id = 4, AppreciationName = "مقبول" },
                new Appreciation { Id = 5, AppreciationName = "ضعيف" }

            );
        }
    }
}
