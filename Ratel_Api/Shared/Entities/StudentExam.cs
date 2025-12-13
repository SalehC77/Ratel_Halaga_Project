using Ratel_Api.Features.Exams;

namespace Ratel_Api.Shared.Entities
{
    public class StudentExam
    {
        public int Id { get; set; }

        public int ExamId { get; set; }
        public Exam Exam { get; set; } = null!;

        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        public ExamCategory ExamCategory { get; set; }


        public decimal? Degree { get; set; }

        public int? AppreciationId { get; set; }
        public Appreciation? Appreciation { get; set; }

        public string? Notes { get; set; }

        // Only for Memorization exams:
        public StudentMemorizationExam? MemorizationDetail { get; set; }
    }

}
