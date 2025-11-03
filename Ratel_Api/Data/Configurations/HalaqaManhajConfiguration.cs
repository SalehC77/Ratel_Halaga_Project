using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class HalaqaManhajConfiguration : IEntityTypeConfiguration<HalaqaManhaj>
    {
        public void Configure(EntityTypeBuilder<HalaqaManhaj> builder)
        {
            builder.ToTable("HalaqaManhaj");

            builder.HasKey(e => e.HalaqaManhajId);
            builder.Property(e => e.HalaqaManhajId).HasColumnName("HalaqaManhajID");
            builder.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
            builder.Property(e => e.ManahjID).HasColumnName("ManhajID");

            builder.HasKey(e => e.HalaqaManhajId);

            builder.HasOne(e => e.Halaqa)
                .WithMany(h => h.HalaqaManhajs)
                .HasForeignKey(e => e.HalaqaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Manhaj)
                .WithMany()
                .HasForeignKey(e => e.ManahjID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new HalaqaManhaj { HalaqaManhajId = 1, HalaqaId = 1, ManahjID = 1 },
                new HalaqaManhaj { HalaqaManhajId = 2, HalaqaId = 2, ManahjID = 2 },
                new HalaqaManhaj { HalaqaManhajId = 3, HalaqaId = 3, ManahjID = 3 },
                new HalaqaManhaj { HalaqaManhajId = 4, HalaqaId = 4, ManahjID = 4 },
                new HalaqaManhaj { HalaqaManhajId = 5, HalaqaId = 5, ManahjID = 5 },
                new HalaqaManhaj { HalaqaManhajId = 6, HalaqaId = 6, ManahjID = 6 },
                new HalaqaManhaj { HalaqaManhajId = 7, HalaqaId = 7, ManahjID = 7 },
                new HalaqaManhaj { HalaqaManhajId = 8, HalaqaId = 8, ManahjID = 8 },
                new HalaqaManhaj { HalaqaManhajId = 9, HalaqaId = 9, ManahjID = 9 },
                new HalaqaManhaj { HalaqaManhajId = 10, HalaqaId = 10, ManahjID = 10 }
            );
        }
    }
}

