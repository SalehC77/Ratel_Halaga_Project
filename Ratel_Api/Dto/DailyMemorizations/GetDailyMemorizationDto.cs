using Ratel_Api.Dto.DailyMemorizations;
using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyMemorizations
{
    public class GetDailyMemorizationDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = null!;
        public DateTime Date { get; set; }
        public string Surah { get; set; }
        public int FromSurah { get; set; }
        public int ToSurah { get; set; }
        public decimal BaseScore { get; set; }
        public decimal Penalty { get; set; }
        public decimal FinalScore { get; set; }
        public string AppreciationName { get; set; }
    }


}
