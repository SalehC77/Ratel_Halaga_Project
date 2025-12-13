namespace Ratel_Api.Features.Exams.ExamsDto.TeacherExamDto
{
    public class SaveStudentMemorizationExamDto
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }

        public string FromSurah { get; set; } = string.Empty;
        public string ToSurah { get; set; } = string.Empty;
        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public decimal? BaseScore { get; set; }

        public List<StudentExamMistakeInputDto> Mistakes { get; set; } = new();
        public string? Notes { get; set; }
    }
}
