using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public partial class DailyMemorization
{
    public int Id { get; set; }
    [ForeignKey("Student")]
    public int StudentID { get; set; }
    public DateTime? Date { get; set; }

    public string? Surah { get; set; }

    public int? FromPage { get; set; }
    
    public int? ToPage { get; set; }
    public int StudentGrade { get; set; }
    public string Appreciation { get; set; }
    public virtual Student Student { get; set; } = null;
    public ICollection<DailyMemorizationMistakes>? DailyMemorizationMistakes { get; set; }
}
