using Ratel_Api.enums;

namespace Ratel_Api.Dto.Exams
{
    public class AddExamDto
    {
        public ExamCategory ExamCategory { get; set; }

        public int ExamTypeId { get; set; }     
        public int HalaqaId { get; set; }        
        public int? ManhajId { get; set; }      

        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }

        public string UserId { get; set; } = null!;
        public string? Notes { get; set; }

        public string FromSurah { get; set; }
        public string ToSurah { get; set; }
        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public decimal? BaseScore { get; set; }
        public decimal ExamDegree { get; set; }

        public List<ExamMistakeInputDto> Mistakes { get; set; } = new();
    }
}
