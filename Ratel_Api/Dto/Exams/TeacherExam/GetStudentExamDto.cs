using Ratel_Api.enums;

namespace Ratel_Api.Dto.Exams.TeacherExam
{

    public class GetStudentExamDto
    {
        public int Id { get; set; }

        public int ExamId { get; set; }
        public string ExamTypeName { get; set; } = string.Empty;
        public decimal ExamDegree { get; set; }
        public ExamCategory ExamCategory { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public decimal? Degree { get; set; }
        public int? AppreciationId { get; set; }
        public string AppreciationName { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public string? FromSurah { get; set; }
        public string? ToSurah { get; set; }
        public int? FromNumber { get; set; }
        public int? ToNumber { get; set; }

        public decimal? BaseScore { get; set; }
        public decimal? FinalScore { get; set; }
        public decimal? TotalPenalty { get; set; }

        public List<StudentExamMistakeDto> Mistakes { get; set; } = new();
    }

}
