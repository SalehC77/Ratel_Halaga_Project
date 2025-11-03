using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class PathHalaqaRelationshipConfiguration : IEntityTypeConfiguration<PathHalaqaRelationship>
    {
        public void Configure(EntityTypeBuilder<PathHalaqaRelationship> builder)
        {
            builder.ToTable("Path_Halaqa_Relationship");

            builder.HasKey(e => e.PathHalaqaId);
            builder.Property(e => e.PathHalaqaId).HasColumnName("PathHalaqaID");
            builder.Property(e => e.PathId).HasColumnName("PathID");
            builder.Property(e => e.HalaqaId).HasColumnName("HalaqaID");

            builder.HasData(
               new PathHalaqaRelationship { PathHalaqaId = 1, HalaqaId = 1, MemorizationPathPathId = 1, PathId = 1 },
               new PathHalaqaRelationship { PathHalaqaId = 2, HalaqaId = 2, MemorizationPathPathId = 2, PathId = 2 },
               new PathHalaqaRelationship { PathHalaqaId = 3, HalaqaId = 3, MemorizationPathPathId = 3, PathId = 3 },
               new PathHalaqaRelationship { PathHalaqaId = 4, HalaqaId = 4, MemorizationPathPathId = 4, PathId = 4 },
               new PathHalaqaRelationship { PathHalaqaId = 5, HalaqaId = 5, MemorizationPathPathId = 5, PathId = 5 },
               new PathHalaqaRelationship { PathHalaqaId = 6, HalaqaId = 6, MemorizationPathPathId = 1, PathId = 1 },
               new PathHalaqaRelationship { PathHalaqaId = 7, HalaqaId = 7, MemorizationPathPathId = 2, PathId = 2 },
               new PathHalaqaRelationship { PathHalaqaId = 8, HalaqaId = 8, MemorizationPathPathId = 3, PathId = 3 },
               new PathHalaqaRelationship { PathHalaqaId = 9, HalaqaId = 9, MemorizationPathPathId = 4, PathId = 4 },
               new PathHalaqaRelationship { PathHalaqaId = 10, HalaqaId = 10, MemorizationPathPathId = 5, PathId = 5 }
           );

        }
    }
}
