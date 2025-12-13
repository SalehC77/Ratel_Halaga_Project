namespace Ratel_Api.Features.Exams.ExamsDto
{
    public class UpdateExamDto
    {
        public decimal ExamDegree { get; set; }

        public int HalaqaId { get; set; }
        public int? ManhajId { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public int UserId { get; set; } 
        public string? Notes { get; set; }

        public int ExamTypeId { get; set; }
        public ExamCategory ExamCategory { get; set; }
    }

}
