namespace Ratel_Api.Dto.DailyRecords
{
    public class DailyRecordMistakeDto
    {
        public int MistakeTypeId { get; set; }
        public string MistakeTypeName { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal PenaltyPerMistake { get; set; }
        public decimal TotalPenalty => PenaltyPerMistake * Count;
    }
}
