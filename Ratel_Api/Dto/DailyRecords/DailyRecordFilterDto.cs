using Ratel_Api.enums;

namespace Ratel_Api.Dto.DailyRecords
{
    public class DailyRecordFilterDto
    {
        public int? StudentId { get; set; }

        public DailyRecordType? Type { get; set; }

        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int Page { get; set; } = 1 ;
        public int PageSize { get; set;} = 10 ;

    }
}
