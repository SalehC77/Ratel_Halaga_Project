using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Dto.DailyReviews
{
    public class UpdateDailyReviewDto
    {
        
            public int Id { get; set; }
            public int StudentID { get; set; }
            public DateOnly? Date { get; set; }
            public string Surah { get; set; }

            public int FromPage { get; set; }
            public int ToPage { get; set; }

            public List<UpdateDailyReviewMistakesDto>? ReviewMistakesDtos { get; set; }


    }





   

}


