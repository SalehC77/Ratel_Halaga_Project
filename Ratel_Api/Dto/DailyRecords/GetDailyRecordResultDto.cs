using Ratel_Api.enums;

namespace Ratel_Api.Dto.DailyRecords
{
    public class GetDailyRecordResultDto
    {
        public DailyRecordType Type { get; set; }

        public GetDailyRecordDto? Memorization { get; set; }

        public GetDailyRecordDto? Review { get; set; }
    }
}
