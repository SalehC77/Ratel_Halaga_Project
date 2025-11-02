using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyReviews
{
    public class DailyReviewMistakesDto
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
        public string MistakeTypeName { get; set; }
        public static DailyReviewMistakesDto FromEntity(DailyReviewMistakes m)
        {
            return new DailyReviewMistakesDto
            {
                ID = m.ID,
                DailyMemorizationID = m.DailyReviewID,
                MistakeTypeID = m.MistakeTypeID,
                MistakeCount = m.MistakeCount,
                MistakeTypeName = m.MistakeType?.Name ?? string.Empty
            };
        }
    }
}
