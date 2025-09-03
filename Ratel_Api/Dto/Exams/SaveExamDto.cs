namespace Ratel_Api.Dto.Exams
{
    public class SaveExamDto
    {
        public int HalaqaId { get; set; }
        public DateTime SelectedDate { get; set; }
        public string ExamType { get; set; } = null!;
        public List<ExamEntryRowDto> Exams { get; set; } = new();
    }
}
