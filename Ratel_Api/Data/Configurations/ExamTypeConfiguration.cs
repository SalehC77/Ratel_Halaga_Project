using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class ExamTypeConfiguration : IEntityTypeConfiguration<ExamType>
    {
        public void Configure(EntityTypeBuilder<ExamType> builder)
        {
            builder.ToTable("ExamType");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(e => e.Degree)
                .HasColumnType("decimal(5,2)");

            builder.HasData(
                new ExamType { Id = 1, Name = "اختبار منتصف الفصل", Degree = 50m },
                new ExamType { Id = 2, Name = "الاختبار النهائي", Degree = 100m },
                new ExamType { Id = 3, Name = "اختبار أسبوعي", Degree = 10m },
                new ExamType { Id = 4, Name = "اختبار شهري", Degree = 25m },
                new ExamType { Id = 5, Name = "اختبار ربع سنوي", Degree = 40m },
                new ExamType { Id = 6, Name = "اختبار شفهي", Degree = 15m },
                new ExamType { Id = 7, Name = "اختبار عملي", Degree = 20m },
                new ExamType { Id = 8, Name = "اختبار مراجعة", Degree = 30m },
                new ExamType { Id = 9, Name = "اختبار مفاجئ", Degree = 5m },
                new ExamType { Id = 10, Name = "اختبار تعويضي", Degree = 50m }
            );
        }
    }
}
