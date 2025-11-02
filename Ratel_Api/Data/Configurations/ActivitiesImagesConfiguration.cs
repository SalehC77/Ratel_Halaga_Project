using Ratel_Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Ratel_Api.Data.Configurations
{
    public class ActivitiesImagesConfiguration : IEntityTypeConfiguration<ActivityImage>
    {
        public void Configure(EntityTypeBuilder<ActivityImage> builder)
        {


            // Seed data
            builder.HasData(
                new ActivityImage { Id = 1, ImageUrl = "/uploads/activity1_1.jpg", ActivityId = 1 },
                new ActivityImage { Id = 2, ImageUrl = "/uploads/activity1_2.jpg", ActivityId = 1 },
                new ActivityImage { Id = 3, ImageUrl = "/uploads/activity2_1.jpg", ActivityId = 2 },
                new ActivityImage { Id = 4, ImageUrl = "/uploads/activity2_2.jpg", ActivityId = 2 },
                new ActivityImage { Id = 5, ImageUrl = "/uploads/activity3_1.jpg", ActivityId = 3 },
                new ActivityImage { Id = 6, ImageUrl = "/uploads/activity4_1.jpg", ActivityId = 4 },
                new ActivityImage { Id = 7, ImageUrl = "/uploads/activity5_1.jpg", ActivityId = 5 },
                new ActivityImage { Id = 8, ImageUrl = "/uploads/activity6_1.jpg", ActivityId = 6 },
                new ActivityImage { Id = 9, ImageUrl = "/uploads/activity7_1.jpg", ActivityId = 7 },
                new ActivityImage { Id = 10, ImageUrl = "/uploads/activity8_1.jpg", ActivityId = 8 }
            );
        }
        }
}
