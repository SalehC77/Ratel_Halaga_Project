using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyReviews
{
    public class AddDailyReviewDto
    {
        public int StudentID { get; set; }
        public DateOnly? Date { get; set; }
        public string Surah { get; set; }

        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public List<AddDailyReviewMistakesDto>? MistakesDtos { get; set; }
        public static DailyReview ToEntity(AddDailyReviewDto dto, int grade, string appreciation)
        {
            return new DailyReview
            {
                StudentID = dto.StudentID,
                Date = (DateOnly)dto.Date,
                Surah = dto.Surah,
                FromNumber = dto.FromNumber,
                ToNumber = dto.ToNumber,
                StudentGrade = grade,
                Appreciation = appreciation,
                Mistakes = dto.MistakesDtos?
                    .Select(x => new DailyReviewMistakes
                    {
                        MistakeTypeID = x.MistakeTypeID,
                        MistakeCount = x.MistakeCount
                    })
                    .ToList() ?? new List<DailyReviewMistakes>()
            };
        }

    }



}



