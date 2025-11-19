using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class ExamMistake
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        [Required]
        public int MistakeTypeId { get; set; }
        public MistakeType MistakeType { get; set; } = null!;

        public int Count { get; set; }
    }
}
