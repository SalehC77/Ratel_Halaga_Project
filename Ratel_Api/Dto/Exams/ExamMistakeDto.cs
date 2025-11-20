namespace Ratel_Api.Dto.Exams
{
    public class ExamMistakeDto
    {
        public int MistakeTypeId { get; set; }
        public string MistakeTypeName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal PenaltyPerMistake { get; set; }
        public decimal TotalPenalty => PenaltyPerMistake * Count;
    }
}
