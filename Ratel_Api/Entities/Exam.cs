using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public partial class Exam
{
    public int Id { get; set; }
    [ForeignKey("Student")]
    public int StudentID { get; set; }
    [ForeignKey("Manhaj")]
    public int ManhajID { get; set; }
    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string UserId { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
    [ForeignKey("ExamType")]
    public int ExamTypeId { get; set; }
    public decimal? StudentGrade { get; set; }
    public string? StudentAppreciation { get; set; }
    public virtual ExamType? ExamType { get; set; }
    public virtual Student? Student { get; set; }
    public virtual Manhaj? Manhaj { get; set; }
    public ICollection<ExamMistakes>? ExamMistakes { get; set; }
}
