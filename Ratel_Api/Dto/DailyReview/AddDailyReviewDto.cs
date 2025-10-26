using Ratel_Api.Dto.DailyReview;

namespace Ratel_Api.Dto.DailyReview
{
    public class AddDailyReviewDto
    {
        public int StudentID { get; set; }
        public DateOnly? Date { get; set; }
        public string Surah { get; set; }

        public int FromNumber { get; set; }
        public int ToNumber { get; set; }

        public List<AddDailyReviewMistakesDto>? MistakesDtos { get; set; }
       
      
    }

    public class AddDailyReviewMistakesDto : IMistake
    {
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
    }

}



