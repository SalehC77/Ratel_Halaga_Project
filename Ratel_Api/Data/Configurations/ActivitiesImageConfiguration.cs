using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class ActivitiesImageConfiguration : IEntityTypeConfiguration<ActivityImage>
    {
        public void Configure(EntityTypeBuilder<ActivityImage> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("ActivityImageID");

            builder.Property(e => e.ImageUrl)
                .HasMaxLength(200)
                .HasColumnName("ImageURL");




            //// Seed Arabic data
            //builder.HasData(
            //    new ActivitiesImage
            //    {
            //        ActivityImageId = 1,
            //        Caption = "رحلة علمية لطلاب الحلقات",
            //        ImageUrl = "/images/activities/trip1.jpg",
            //        UploadedAt = DateTime.Now.AddDays(-30),
            //        ExpenseId = 1
            //    }
            //);
        }
    }
}