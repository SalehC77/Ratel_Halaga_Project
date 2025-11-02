namespace Ratel_Api.Dto.DailyReviews
{
    public class AddDailyReviewMistakesDto : IMistake
    {
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
    }
}
