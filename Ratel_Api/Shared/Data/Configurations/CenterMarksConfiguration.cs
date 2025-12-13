using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class CenterMarksConfiguration : IEntityTypeConfiguration<CenterMarks>
    {
        public void Configure(EntityTypeBuilder<CenterMarks> builder)
        {
            builder.ToTable("CenterMarks");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.DailyMemorizationMarks)
                   .IsRequired();

            builder.Property(e => e.DailyReviewMarks)
                   .IsRequired();


            builder.HasData(
                new CenterMarks
                {
                    Id = 1,
                    DailyMemorizationMarks = 20,
                    DailyReviewMarks = 15,

                }
            );
        }
    }
}
