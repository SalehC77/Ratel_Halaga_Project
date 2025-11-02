using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyReviews
{
    public class ShowDailyReviewDto
    {
        public int Id { get; set; }
        public int StudentID { get; set; }
        public DateOnly? Date { get; set; }
        public string Surah { get; set; }
        public int FromNumber { get; set; }
        public int ToNumber { get; set; }
        public int StudentGrade { get; set; }
        public string Appreciation { get; set; }
        public List<DailyReviewMistakesDto>? MistakesDtos { get; set; }
        public static ShowDailyReviewDto FromEntity(DailyReview r)
        {
            return new ShowDailyReviewDto
            {
                Id = r.Id,
                StudentID = r.StudentID,
                Date = r.Date,
                Surah = r.Surah,
                FromNumber = r.FromNumber,
                ToNumber = r.ToNumber,
                StudentGrade = r.StudentGrade,
                Appreciation = r.Appreciation,
                MistakesDtos = r.Mistakes?
                    .Select(DailyReviewMistakesDto.FromEntity)
                    .ToList() ?? new List<DailyReviewMistakesDto>()
            };
        }
    }



}
