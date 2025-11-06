using Ratel_Api.Interfaces;

namespace Ratel_Api.Dto.DailyReviews
{
    public class DailyReviewMistakeDto: IMistakeDto
    {
        public int MistakeTypeId { get; set; }
        public int MistakeCount { get; set; }
    }
}
