using Ratel_Api.enums;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public class Exam
{
    [Key]
    public int Id { get; set; }

    public decimal ExamDegree { get; set; }

    public int? ManhajId { get; set; }
    public Manhaj? Manhaj { get; set; }

    public int HalaqaId { get; set; }
    public Halaqa Halaqa { get; set; } = null!;

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    [Required]
    public string UserId { get; set; } = null!;

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    [Required]
    public int ExamTypeId { get; set; }   
    public ExamType ExamType { get; set; } = null!;

    public int AppreciationId { get; set; }
    public Appreciation Appreciation { get; set; } = null!;

    public ExamCategory ExamCategory { get; set; }

    public MemorizationExam? MemorizationExam { get; set; }

  


     
    

}

