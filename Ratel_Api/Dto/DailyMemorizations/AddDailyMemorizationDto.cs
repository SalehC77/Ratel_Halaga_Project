using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyMemorizations
{
    public class AddDailyMemorizationDto
    {
        public int StudentID { get; set; }
        public DateTime? Date { get; set; }
        public string Surah { get; set; }

        public int FromPage { get; set; }
        public int ToPage { get; set; }

        public List<AddDailyMemorizationMistakesDto>? DailyMemorizationMistakesDtos { get; set; }

        public static DailyMemorization ToEntity(AddDailyMemorizationDto dto, int grade, string appreciation)
        {
            return new DailyMemorization
            {
                StudentID = dto.StudentID,
                Date = dto.Date ?? DateTime.Today,
                Surah = dto.Surah,
                FromPage = dto.FromPage,
                ToPage = dto.ToPage,
                StudentGrade = grade,
                Appreciation = appreciation,
                DailyMemorizationMistakes = dto.DailyMemorizationMistakesDtos?
                    .Select(x => new DailyMemorizationMistakes
                    {
                        MistakeTypeID = x.MistakeTypeID,
                        MistakeCount = x.MistakeCount
                    })
                    .ToList() ?? new List<DailyMemorizationMistakes>()
            };
        }
    }

}



