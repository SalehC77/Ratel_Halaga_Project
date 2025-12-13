using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class AppreciationAndGradesConfiguration : IEntityTypeConfiguration<AppreciationAndGrade>
    {
        public void Configure(EntityTypeBuilder<AppreciationAndGrade> builder)
        {
            builder.ToTable("AppreciationAndGrades");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.MinimumScore).IsRequired();
            builder.Property(e => e.MaximumScore).IsRequired();

       


            builder.HasData(
                new AppreciationAndGrade { Id = 1, AppreciationId = 1 , MinimumScore = 90, MaximumScore = 100 },
                new AppreciationAndGrade { Id = 2, AppreciationId = 2 , MinimumScore = 80, MaximumScore = 89 },
                new AppreciationAndGrade { Id = 3, AppreciationId = 3 , MinimumScore = 70, MaximumScore = 79 },
                new AppreciationAndGrade { Id = 4, AppreciationId = 4, MinimumScore = 50, MaximumScore = 69 },
                new AppreciationAndGrade { Id = 5, AppreciationId = 5, MinimumScore = 1, MaximumScore = 49 }

            );
        }
    }
}
