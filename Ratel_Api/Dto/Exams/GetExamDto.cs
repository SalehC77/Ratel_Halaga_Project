using Ratel_Api.enums;

namespace Ratel_Api.Dto.Exams
{
    public class GetExamDto
    {
        public int Id { get; set; }

        public int ExamDegree { get; set; }                
        public int ExamTypeId { get; set; }
        public string ExamTypeName { get; set; } = string.Empty;

        public int HalaqaId { get; set; }
        public string HalaqaName { get; set; } = string.Empty;

        public int? ManhajId { get; set; }
        public string? ManhajName { get; set; }

        public ExamCategory ExamCategory { get; set; }

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public string UserId { get; set; } = null!;
        public string? Notes { get; set; }

        public int AppreciationId { get; set; }
        public string AppreciationName { get; set; } = string.Empty;

        public string FromSurah { get; set; }
        public string ToSurah { get; set; }
        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public decimal? BaseScore { get; set; }
        public decimal? FinalScore { get; set; }
        public decimal? TotalPenalty { get; set; }

        public List<ExamMistakeDto> Mistakes { get; set; } = new();
    }
}
