using Ratel_Api.Entities;

namespace Ratel_Api.Dto.Exams
{
    public class ReturnExamDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public string HalagaName { get; set; } = null!;
        public int ManhajId { get; set; }
        public string ManhajName { get; set; } = null!;
        public int ExamTypeId { get; set; }
        public string ExamTypeName { get; set; } = null!;
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        //public double? MemorizeScore { get; set; }
        //public double? ReviewScore { get; set; }
        //public double? TotalScore { get; set; }
        public string? Notes { get; set; }
        public decimal StudentGrade { get; set; }
        public string StudentAppreciation { get; set; }
        public ICollection<ExamMistakes>? ExamMistakes { get; set; }
    }
}
