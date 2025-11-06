using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public class Exam
{
    public int Id { get; set; }
    public int StudentID { get; set; }
    public int? ManhajID { get; set; }

    [Required]
    [MaxLength(50)]
    public string? FromSurah { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string? ToSurah { get; set; } = string.Empty;

    [Required]
    public int? FromNumber { get; set; }

    [Required]
    public int? ToNumber { get; set; }

    public decimal BaseScore { get; set; }
    public decimal Penalty { get; set; }
    public decimal FinalScore { get; set; }

    public int AppreciationID { get; set; }

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public string UserId { get; set; } = null!;
    public string? Notes { get; set; }


    public int ExamTypeId { get; set; }
    public string? AppreciationId { get; set; }
    
    public virtual ExamType ExamType { get; set; }
    public virtual Student Student { get; set; }
    public virtual Manhaj? Manhaj { get; set; }
    public ICollection<ExamMistakes>? ExamMistakes { get; set; }
}

