using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class PathHalaqaRelationshipConfiguration : IEntityTypeConfiguration<PathHalaqaRelationship>
    {
        public void Configure(EntityTypeBuilder<PathHalaqaRelationship> builder)
        {
            builder.ToTable("Path_Halaqa_Relationship");


            builder.HasData(
               new PathHalaqaRelationship { Id = 1, HalaqaId = 1, MemorizationPathPathId = 1, PathId = 1 },
               new PathHalaqaRelationship { Id = 2, HalaqaId = 2, MemorizationPathPathId = 2, PathId = 2 },
               new PathHalaqaRelationship { Id = 3, HalaqaId = 3, MemorizationPathPathId = 3, PathId = 3 },
               new PathHalaqaRelationship { Id = 4, HalaqaId = 4, MemorizationPathPathId = 4, PathId = 4 },
               new PathHalaqaRelationship { Id = 5, HalaqaId = 5, MemorizationPathPathId = 5, PathId = 5 },
               new PathHalaqaRelationship { Id = 6, HalaqaId = 6, MemorizationPathPathId = 1, PathId = 1 },
               new PathHalaqaRelationship { Id = 7, HalaqaId = 7, MemorizationPathPathId = 2, PathId = 2 },
               new PathHalaqaRelationship { Id = 8, HalaqaId = 8, MemorizationPathPathId = 3, PathId = 3 },
               new PathHalaqaRelationship { Id = 9, HalaqaId = 9, MemorizationPathPathId = 4, PathId = 4 },
               new PathHalaqaRelationship { Id = 10, HalaqaId = 10, MemorizationPathPathId = 5, PathId = 5 }
           );

        }
    }
}
