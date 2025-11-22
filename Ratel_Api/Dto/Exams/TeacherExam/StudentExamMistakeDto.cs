namespace Ratel_Api.Dto.Exams.TeacherExam
{
    public class StudentExamMistakeDto
    {
        public int MistakeTypeId { get; set; }
        public string MistakeTypeName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal PenaltyPerMistake { get; set; }
        public decimal TotalPenalty { get; set; }
    }
}
