using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class GradesTypeConfiguration : IEntityTypeConfiguration<GradesType>
    {
        public void Configure(EntityTypeBuilder<GradesType> builder)
        {
            builder.ToTable("GradesType");

            builder.HasKey(e => e.ID);

            builder.Property(e => e.TypeName)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasData(
                new GradesType { ID = 1, TypeName = "ممتاز" },
                new GradesType { ID = 2, TypeName = "جيد جدًا" },
                new GradesType { ID = 3, TypeName = "جيد" },
                new GradesType { ID = 4, TypeName = "متوسط" },
                new GradesType { ID = 5, TypeName = "ضعيف" },
                new GradesType { ID = 6, TypeName = "راسب" },
                new GradesType { ID = 7, TypeName = "متميز" },
                new GradesType { ID = 8, TypeName = "مرضي" },
                new GradesType { ID = 9, TypeName = "يحتاج تحسين" },
                new GradesType { ID = 10, TypeName = "غير مكتمل" }
            );
        }
    }
}
