using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class HalaqaManhajConfiguration : IEntityTypeConfiguration<HalaqaManhaj>
    {
        public void Configure(EntityTypeBuilder<HalaqaManhaj> builder)
        {
            builder.ToTable("HalaqaManhaj");


            builder.HasOne(e => e.Halaqa)
                .WithMany(h => h.HalaqaManhajs)
                .HasForeignKey(e => e.HalaqaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Manhaj)
                .WithMany()
                .HasForeignKey(e => e.ManahjId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new HalaqaManhaj { Id = 1, HalaqaId = 1, ManahjId = 1 },
                new HalaqaManhaj { Id = 2, HalaqaId = 2, ManahjId = 2 },
                new HalaqaManhaj { Id = 3, HalaqaId = 3, ManahjId = 3 },
                new HalaqaManhaj { Id = 4, HalaqaId = 4, ManahjId = 4 },
                new HalaqaManhaj { Id = 5, HalaqaId = 5, ManahjId = 5 },
                new HalaqaManhaj { Id = 6, HalaqaId = 6, ManahjId = 6 },
                new HalaqaManhaj { Id = 7, HalaqaId = 7, ManahjId = 7 },
                new HalaqaManhaj { Id = 8, HalaqaId = 8, ManahjId = 8 },
                new HalaqaManhaj { Id = 9, HalaqaId = 9, ManahjId = 9 },
                new HalaqaManhaj { Id = 10, HalaqaId = 10, ManahjId = 10 }
            );
        }
    }
}

