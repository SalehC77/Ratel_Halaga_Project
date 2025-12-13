namespace Ratel_Api.Shared.Entities;

public partial class PathHalaqaRelationship
{
    public int Id { get; set; }

    public int PathId { get; set; }

    public int HalaqaId { get; set; }

    public int MemorizationPathPathId { get; set; }

    public virtual Halaqa Halaqa { get; set; } = null!;

    public virtual MemorizationPath MemorizationPath { get; set; } = null!;
}
