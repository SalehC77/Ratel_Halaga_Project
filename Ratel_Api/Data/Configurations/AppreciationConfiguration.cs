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
                new Appreciation { ID = 1, AppreciationName = "جهد ممتاز" },
                new Appreciation { ID = 2, AppreciationName = "تقدم كبير" },
                new Appreciation { ID = 3, AppreciationName = "عمل جيد" },
                new Appreciation { ID = 4, AppreciationName = "أداء متوسط" },
                new Appreciation { ID = 5, AppreciationName = "يحتاج إلى تحسين" },
                new Appreciation { ID = 6, AppreciationName = "إنجاز متميز" },
                new Appreciation { ID = 7, AppreciationName = "تحسن مستمر" },
                new Appreciation { ID = 8, AppreciationName = "مجتهد" },
                new Appreciation { ID = 9, AppreciationName = "انضباط رائع" },
                new Appreciation { ID = 10, AppreciationName = "سلوك إيجابي" }
            );
        }
    }
}
