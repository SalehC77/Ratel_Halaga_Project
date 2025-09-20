using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class DailyReview
{
    public int Id { get; set; }

    public DateOnly Date { get; set; }

    public string Surah { get; set; } = null!;

    public int FromNumber { get; set; }

    public int ToNumber { get; set; }
}
