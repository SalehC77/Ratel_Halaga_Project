using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public partial class HalaqaManhaj
{
    public int HalaqaManhajId { get; set; }

    public int? HalaqaId { get; set; }

    public int? ManahjID { get; set; }

    public virtual Halaqa? Halaqa { get; set; }

    public virtual Manhaj? Manhaj { get; set; }
}
