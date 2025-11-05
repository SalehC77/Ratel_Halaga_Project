using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Dto.DailyMemorizations
{


    public class UpdateDailyMemorizationDto
    {
        public DateTime Date { get; set; }
        public string Surah { get; set; }
        public int FromSurah { get; set; }
        public int ToSurah { get; set; }
        public int StudentGrade { get; set; }
        public List<DailyMemorizationMistakeDto> DailyMemorizationMistakes { get; set; } = new();
    }


}


