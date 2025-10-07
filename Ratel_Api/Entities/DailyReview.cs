using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public partial class DailyReview
{
    public int Id { get; set; }
    [ForeignKey("Student")]
    public int StudentID { get; set; }
    public DateOnly Date { get; set; }

    public string Surah { get; set; } = null!;

    public int FromNumber { get; set; }

    public int ToNumber { get; set; }
    public int StudentGrade { get; set; }
    public string Appreciation { get; set; }
    public virtual Student Student { get; set; } = null;
    public ICollection<DailyReviewMistakes>? Mistakes { get; set; }
}
