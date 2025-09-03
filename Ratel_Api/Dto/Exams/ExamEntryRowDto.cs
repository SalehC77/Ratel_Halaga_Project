namespace Ratel_Api.Dto.Exams
{
    public class ExamEntryRowDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public double? MemorizeScore { get; set; }
        public double? ReviewScore { get; set; }
        public double? TotalScore { get; set; }
        public string? Notes { get; set; }
    }
}
