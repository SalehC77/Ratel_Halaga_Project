using Ratel_Api.enums;

namespace Ratel_Api.Dto.DailyRecords
{
    public class GetDailyRecordDto
    {
        public int Id { get; set; }
        public DailyRecordType Type { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public string FromSurah { get; set; } = string.Empty;
        public string ToSurah { get; set; } = string.Empty;

        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public decimal BaseScore { get; set; }
        public decimal FinalScore { get; set; }
        public decimal TotalPenalty { get; set; }

        public int? AppreciationId { get; set; }
        public string AppreciationName { get; set; } = string.Empty;

        public List<DailyRecordMistakeDto> Mistakes { get; set; } = new();
    }
}
