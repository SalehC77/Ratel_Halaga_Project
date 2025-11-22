using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Dto.Halaga;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class HalaqaConfiguration : IEntityTypeConfiguration<Halaqa>
    {
        public void Configure(EntityTypeBuilder<Halaqa> builder)
        {
            builder.ToTable("Halaqa");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Name)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(h => h.Period)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(h => h.TeacherId).IsRequired();
            builder.Property(h => h.AcademicYearId).IsRequired();

            builder.Property(h => h.Status)
                   .IsRequired();

            builder.HasOne(h => h.Teacher)
                   .WithMany(t => t.Halaqas)
                   .HasForeignKey(h => h.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(h => h.AcademicYear)
                   .WithMany(ay => ay.Halaqas)
                   .HasForeignKey(h => h.AcademicYearId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Seed Arabic data
            builder.HasData(
                new Halaqa { Id = 1, Name = "Õ·ﬁ… «·‰Ê—", Period = "’»«ÕÌ", TeacherId = 1, AcademicYearId = 1, Status = HalaqaStatus.Beginner, Capacity = 20 },
                new Halaqa { Id = 2, Name = "Õ·ﬁ… «·›—ﬁ«‰", Period = "„”«∆Ì", TeacherId = 2, AcademicYearId = 2, Status = HalaqaStatus.Intermediate, Capacity = 25 },
                new Halaqa { Id = 3, Name = "Õ·ﬁ… «·≈Ì„«‰", Period = "’»«ÕÌ", TeacherId = 3, AcademicYearId = 3, Status = HalaqaStatus.Advanced, Capacity = 18 },
                new Halaqa { Id = 4, Name = "Õ·ﬁ… «·ÂœÏ", Period = "„”«∆Ì", TeacherId = 4, AcademicYearId = 4, Status = HalaqaStatus.Beginner, Capacity = 22 },
                new Halaqa { Id = 5, Name = "Õ·ﬁ… «·›·«Õ", Period = "’»«ÕÌ", TeacherId = 5, AcademicYearId = 5, Status = HalaqaStatus.Intermediate, Capacity = 24 },
                new Halaqa { Id = 6, Name = "Õ·ﬁ… «· ﬁÊÏ", Period = "„”«∆Ì", TeacherId = 6, AcademicYearId = 7, Status = HalaqaStatus.Advanced, Capacity = 20 },
                new Halaqa { Id = 7, Name = "Õ·ﬁ… «·»—", Period = "’»«ÕÌ", TeacherId = 7, AcademicYearId = 8, Status = HalaqaStatus.Beginner, Capacity = 26 },
                new Halaqa { Id = 8, Name = "Õ·ﬁ… «·≈Õ”«‰", Period = "„”«∆Ì", TeacherId = 8, AcademicYearId = 1, Status = HalaqaStatus.Intermediate, Capacity = 21 },
                new Halaqa { Id = 9, Name = "Õ·ﬁ… «·’œÌﬁ", Period = "’»«ÕÌ", TeacherId = 9, AcademicYearId = 1, Status = HalaqaStatus.Advanced, Capacity = 19 },
                new Halaqa { Id = 10, Name = "Õ·ﬁ… «·›«—Êﬁ", Period = "„”«∆Ì", TeacherId = 10, AcademicYearId = 1, Status = HalaqaStatus.Beginner, Capacity = 23 }
            );
        }
    }
}
