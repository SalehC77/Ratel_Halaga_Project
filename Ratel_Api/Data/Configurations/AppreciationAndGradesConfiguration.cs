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

       

            builder.HasOne(e => e.Appreciation)
                .WithMany(a => a.AppreciationAndGrades)
                .HasForeignKey(e => e.AppreciationID)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new AppreciationAndGrades { ID = 1, AppreciationID = 1 , MinimumScore = 90, MaximumScore = 100 },
                new AppreciationAndGrades { ID = 2, AppreciationID = 2 , MinimumScore = 80, MaximumScore = 89 },
                new AppreciationAndGrades { ID = 3, AppreciationID = 3 , MinimumScore = 70, MaximumScore = 79 },
                new AppreciationAndGrades { ID = 4, AppreciationID = 4, MinimumScore = 50, MaximumScore = 69 },
                new AppreciationAndGrades { ID = 5, AppreciationID = 5, MinimumScore = 1, MaximumScore = 49 }

            );
        }
    }
}
