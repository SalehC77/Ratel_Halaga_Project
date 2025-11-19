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

            builder.Property(e => e.PenaltyPerMistake)
                .HasColumnType("decimal(5,2)")
                .IsRequired();

            // Seed data
            builder.HasData(
                new MistakeType { Id = 1, Name = "خطأ في النطق", PenaltyPerMistake = 1.0m },
                new MistakeType { Id = 2, Name = "كلمة ناقصة", PenaltyPerMistake = 2.0m },
                new MistakeType { Id = 3, Name = "كلمة زائدة", PenaltyPerMistake = 1.5m },
                new MistakeType { Id = 4, Name = "تجاوز آية", PenaltyPerMistake = 3.0m },
                new MistakeType { Id = 5, Name = "خطأ في أحكام التجويد", PenaltyPerMistake = 1.0m },
                new MistakeType { Id = 6, Name = "نقص في الحفظ", PenaltyPerMistake = 2.5m },
                new MistakeType { Id = 7, Name = "ضعف في الاسترجاع", PenaltyPerMistake = 1.5m },
                new MistakeType { Id = 8, Name = "خطأ في المعنى", PenaltyPerMistake = 2.0m },
                new MistakeType { Id = 9, Name = "بطء في التلاوة", PenaltyPerMistake = 0.5m },
                new MistakeType { Id = 10, Name = "قلة التركيز", PenaltyPerMistake = 1.0m }
            );
        }
    }
}
