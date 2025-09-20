using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class DailyMemorization
{
    public int Id { get; set; }

    public DateTime? Date { get; set; }

    public string? Surah { get; set; }

    public int? FromPage { get; set; }

    public int? ToPage { get; set; }
}
