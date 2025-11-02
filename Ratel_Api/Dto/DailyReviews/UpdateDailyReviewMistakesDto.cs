namespace Ratel_Api.Dto.DailyReviews
{
    public class UpdateDailyReviewMistakesDto : IMistake
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
    }
}
