using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class CenterSettingConfiguration : IEntityTypeConfiguration<CenterSetting>
    {
        public void Configure(EntityTypeBuilder<CenterSetting> builder)
        {
            builder.ToTable("CenterSetting");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("ID");

            builder.Property(e => e.SettingName)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(e => e.Value)
                   .HasColumnType("decimal(10,2)");

            // Seed initial settings
            builder.HasData(
                new CenterSetting
                {
                    Id = 1,
                    SettingName = "DailyMemorization.BaseScore",
                    Value = 10.0m
                },
                new CenterSetting
                {
                    Id = 2,
                    SettingName = "DailyReview.BaseScore",
                    Value = 5.0m
                },
                new CenterSetting
                {
                    Id = 3,
                    SettingName = "Exam.BaseScore",
                    Value = 20.0m
                }
            );
        }
    }
}

