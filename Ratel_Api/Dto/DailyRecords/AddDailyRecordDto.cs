using Ratel_Api.enums;

namespace Ratel_Api.Dto.DailyRecords
{
    public class AddDailyRecordDto
    {
        public DailyRecordType Type { get; set; }

        public int StudentId { get; set; }

        public DateOnly Date { get; set; }

        public string FromSurah { get; set; } = string.Empty;
        public string ToSurah { get; set; } = string.Empty;

        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public List<DailyRecordMistakeInputDto> Mistakes { get; set; } = new();
    }
}
