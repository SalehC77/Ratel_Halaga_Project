using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class MistakeTypeConfiguration : IEntityTypeConfiguration<MistakeType>
    {
        public void Configure(EntityTypeBuilder<MistakeType> builder)
        {
            builder.ToTable("MistakeType");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Degree)
                .HasColumnType("decimal(5,2)");

            builder.HasData(
                new MistakeType { Id = 1, Name = "خطأ في النطق", Degree = 1.0m },
                new MistakeType { Id = 2, Name = "كلمة ناقصة", Degree = 2.0m },
                new MistakeType { Id = 3, Name = "كلمة زائدة", Degree = 1.5m },
                new MistakeType { Id = 4, Name = "تجاوز آية", Degree = 3.0m },
                new MistakeType { Id = 5, Name = "خطأ في أحكام التجويد", Degree = 1.0m },
                new MistakeType { Id = 6, Name = "نقص في الحفظ", Degree = 2.5m },
                new MistakeType { Id = 7, Name = "ضعف في الاسترجاع", Degree = 1.5m },
                new MistakeType { Id = 8, Name = "خطأ في المعنى", Degree = 2.0m },
                new MistakeType { Id = 9, Name = "بطء في التلاوة", Degree = 0.5m },
                new MistakeType { Id = 10, Name = "قلة التركيز", Degree = 1.0m }
            );
        }
    }
}
