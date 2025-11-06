using System.Collections.Generic;

namespace Ratel_Api.Dto.DailyReviews
{
    public class GetDailyReviewDetailsDto : GetDailyReviewDto
    {
        public List<DailyReviewMistakeDto> Mistakes { get; set; } = new();
    }
}

