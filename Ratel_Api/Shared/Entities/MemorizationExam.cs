using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Shared.Entities
{
    public class MemorizationExam
    {
        public int Id { get; set; }
        [Key, ForeignKey(nameof(Exam))]
        public int ExamId { get; set; }     
        public Exam Exam { get; set; } = null!;

        [Required, MaxLength(50)]
        public string FromSurah { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string ToSurah { get; set; } = string.Empty;

        [Required]
        public int FromNumber { get; set; }

        [Required]
        public int ToNumber { get; set; }

        public decimal BaseScore { get; set; }
        public decimal FinalScore { get; set; }
        public decimal TotalPenalty { get; set; }

        public ICollection<StudentExamMistake> Mistakes { get; set; } = new List<StudentExamMistake>();
    }

}
