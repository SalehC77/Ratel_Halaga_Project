using System;
using System.Collections.Generic;

namespace Ratel_Api.Dto.DailyReviews
{
    public class UpdateDailyReviewDto
    {
        public DateOnly Date { get; set; }

        public string FromSurah { get; set; } = string.Empty;
        public string ToSurah { get; set; } = string.Empty;


        public int FromNumber { get; set; }
        public int ToNumber { get; set; }
        public int StudentGrade { get; set; }

        public List<DailyReviewMistakeDto> DailyReviewMistakes { get; set; } = new();
    }
}
