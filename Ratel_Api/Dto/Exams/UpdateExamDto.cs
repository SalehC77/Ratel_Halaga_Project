using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Exams
{
    public class UpdateExamDto: AddExamDto
    {
        [Required]
        public int ExamId { get; set; }
    }
}
