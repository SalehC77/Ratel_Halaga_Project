namespace Ratel_Api.Dto.Exams
{
    public class ReturnExamDto
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public DateTime Date { get; set; }
        public double? MemorizeScore { get; set; }
        public double? ReviewScore { get; set; }
        public double? TotalScore { get; set; }
        public string? Notes { get; set; }
        public string ExamType { get; set; } = null!;
    }
}
