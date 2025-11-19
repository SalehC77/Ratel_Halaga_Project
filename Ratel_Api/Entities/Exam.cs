using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public class Exam
{
    public Exam()
    {
        Mistakes = new List<ExamMistake>();
    }
    [Key]
    public int Id { get; set; }


    public int ExamDegree { get; set; }
    public int? ManhajId { get; set; }
    public Manhaj Manhaj { get; set; } = null!;

    public Halaqa halagas { get; set; }

    public int HalaqaId { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    [Required]
    public string UserId { get; set; } = null!;   

    public string? Notes { get; set; }
    public decimal BaseScore { get; set; }
    public decimal FinalScore { get; set; }
    public decimal TotalPenalty { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    [Required]
    public int ExamTypeId { get; set; }
    public ExamType ExamType { get; set; } = null!;

    public int AppreciationId { get; set; }
    public Appreciation Appreciation { get; set; } = null!;

    public ICollection<ExamMistake> Mistakes { get; set; }
        = new List<ExamMistake>();
}

