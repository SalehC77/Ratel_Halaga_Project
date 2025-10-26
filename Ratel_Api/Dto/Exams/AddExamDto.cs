using Ratel_Api.Entities;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Exams
{
    public class AddExamDto
    {
        [Required]
        public int StudentID { get; set; }
        [Required]
        public int ManhajID { get; set; }
        [Required]
        public int ExamTypeId { get; set; }
        [Required]
        public string UserId { get; set; } = null!;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string? Notes { get; set; }
        public Dictionary<int,int>? ExamMistakes { get; set; }
    }
}
