using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class AppreciationAndGradesConfiguration : IEntityTypeConfiguration<AppreciationAndGrades>
    {
        public void Configure(EntityTypeBuilder<AppreciationAndGrades> builder)
        {
            builder.ToTable("AppreciationAndGrades");

            builder.HasKey(e => e.ID);

            builder.Property(e => e.MinimumScore).IsRequired();
            builder.Property(e => e.MaximumScore).IsRequired();

            builder.HasOne(e => e.GradesType)
                .WithMany(g => g.AppreciationAndGrades)
                .HasForeignKey(e => e.GradeTypeID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Appreciation)
                .WithMany(a => a.AppreciationAndGrades)
                .HasForeignKey(e => e.AppreciationID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new AppreciationAndGrades { ID = 1, AppreciationID = 1, GradeTypeID = 1, MinimumScore = 95, MaximumScore = 100 },
                new AppreciationAndGrades { ID = 2, AppreciationID = 2, GradeTypeID = 2, MinimumScore = 90, MaximumScore = 94 },
                new AppreciationAndGrades { ID = 3, AppreciationID = 3, GradeTypeID = 3, MinimumScore = 80, MaximumScore = 89 },
                new AppreciationAndGrades { ID = 4, AppreciationID = 4, GradeTypeID = 4, MinimumScore = 70, MaximumScore = 79 },
                new AppreciationAndGrades { ID = 5, AppreciationID = 5, GradeTypeID = 5, MinimumScore = 60, MaximumScore = 69 },
                new AppreciationAndGrades { ID = 6, AppreciationID = 6, GradeTypeID = 7, MinimumScore = 98, MaximumScore = 100 },
                new AppreciationAndGrades { ID = 7, AppreciationID = 7, GradeTypeID = 8, MinimumScore = 75, MaximumScore = 84 },
                new AppreciationAndGrades { ID = 8, AppreciationID = 8, GradeTypeID = 3, MinimumScore = 85, MaximumScore = 90 },
                new AppreciationAndGrades { ID = 9, AppreciationID = 9, GradeTypeID = 2, MinimumScore = 90, MaximumScore = 95 },
                new AppreciationAndGrades { ID = 10, AppreciationID = 10, GradeTypeID = 4, MinimumScore = 70, MaximumScore = 79 }
            );
        }
    }
}
