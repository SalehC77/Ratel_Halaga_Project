using Ratel_Api.enums;

namespace Ratel_Api.Dto.Exams
{

    public class GetExamDto
    {
        public int Id { get; set; }

        public decimal ExamDegree { get; set; }

        public int HalaqaId { get; set; }
        public string HalaqaName { get; set; } = string.Empty;

        public int? ManhajId { get; set; }
        public string? ManhajName { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public int UserId { get; set; }
        public string? Notes { get; set; }

        public int ExamTypeId { get; set; }
        public string ExamTypeName { get; set; } = string.Empty;

        public ExamCategory ExamCategory { get; set; }
    }
}
