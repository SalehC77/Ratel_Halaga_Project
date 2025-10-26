using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Dto.DailyReview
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


    public class UpdateDailyReviewMistakesDto : IMistake
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
    }


   

}


