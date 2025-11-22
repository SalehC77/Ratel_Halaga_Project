using Ratel_Api.enums;

namespace Ratel_Api.Dto.Exams
{
    public class ExamFilterDto
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? HalaqaId { get; set; }
        public int? ManhajId { get; set; }
        public int? ExamTypeId { get; set; }
        public ExamCategory? ExamCategory { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
