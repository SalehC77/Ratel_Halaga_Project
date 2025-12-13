namespace Ratel_Api.Features.DailyRecords.DailyRecordsDto
{
    public class GetDailyRecordResultDto
    {
        public DailyRecordType Type { get; set; }

        public GetDailyRecordDto? Memorization { get; set; }

        public GetDailyRecordDto? Review { get; set; }
    }
}
