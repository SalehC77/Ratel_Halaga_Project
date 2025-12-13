using System;

namespace Ratel_Api.Shared.Entities;

public partial class HalaqaManhaj
{
    public int Id { get; set; }

    public int HalaqaId { get; set; }

    public int ManahjId { get; set; }

    public virtual Halaqa Halaqa { get; set; }

    public virtual Manhaj Manhaj { get; set; }
}
