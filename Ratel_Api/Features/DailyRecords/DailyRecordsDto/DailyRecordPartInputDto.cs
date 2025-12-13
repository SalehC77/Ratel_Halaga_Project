namespace Ratel_Api.Features.DailyRecords.DailyRecordsDto
{
    public class DailyRecordPartInputDto
    {
        public string FromSurah { get; set; } = string.Empty;
        public string ToSurah { get; set; } = string.Empty;

        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public List<DailyRecordMistakeInputDto> Mistakes { get; set; } = new();
    }
}
