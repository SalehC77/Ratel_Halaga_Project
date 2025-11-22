using Ratel_Api.enums;

namespace Ratel_Api.Dto.DailyRecords
{
    public class UpdateDailyRecordDto
    {
        public DailyRecordType Type { get; set; }
        public int StudentId { get; set; }
        public DateOnly Date { get; set; }

        public DailyRecordPartInputDto? Memorization { get; set; }
        public DailyRecordPartInputDto? Review { get; set; }
    }
}
