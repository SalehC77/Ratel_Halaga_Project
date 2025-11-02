using Ratel_Api.Dto.DailyMemorizations;
using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyMemorizations
{
    public class ShowDailyMemorizationDto
    {
        public int Id { get; set; }
        public int StudentID { get; set; }
        public DateTime? Date { get; set; }
        public string Surah { get; set; }
        public int FromPage { get; set; }
        public int ToPage { get; set; }
        public int StudentGrade { get; set; }
        public string Appreciation { get; set; }
        public List<DailyMemorizationMistakesDto>? DailyMemorizationMistakesDtos { get; set; }
        public static ShowDailyMemorizationDto FromEntity(DailyMemorization m)
        {
            return new ShowDailyMemorizationDto
            {
                Id = m.Id,
                StudentID = m.StudentID,
                Date = m.Date,
                Surah = m.Surah,
                FromPage = m.FromPage ?? 0,
                ToPage = m.ToPage ?? 0,
                StudentGrade = m.StudentGrade,
                Appreciation = m.Appreciation,
                DailyMemorizationMistakesDtos = m.DailyMemorizationMistakes?
                    .Select(x => DailyMemorizationMistakesDto.FromEntity(x))
                    .ToList() ?? new List<DailyMemorizationMistakesDto>()
            };
        }
    }


}
