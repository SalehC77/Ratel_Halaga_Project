namespace Ratel_Api.Features.DailyRecords.DailyRecordsDto
{
    public class AddDailyRecordDto
    {
        public DailyRecordType Type { get; set; }

        public int StudentId { get; set; }
        public DateOnly Date { get; set; }

        public DailyRecordPartInputDto? Memorization { get; set; }
        public DailyRecordPartInputDto? Review { get; set; }
    }
}
