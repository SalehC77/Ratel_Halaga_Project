using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class PathHalaqaRelationship
{
    public int PathHalaqaId { get; set; }

    public int PathId { get; set; }

    public int HalaqaId { get; set; }

    public int MemorizationPathPathId { get; set; }

    public virtual Halaqa Halaqa { get; set; } = null!;

    public virtual MemorizationPath MemorizationPath { get; set; } = null!;
}
