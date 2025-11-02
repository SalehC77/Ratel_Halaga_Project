using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Dto.DailyMemorizations
{
    public class UpdateDailyMemorizationDto
    {
        
            public int Id { get; set; }
            public int StudentID { get; set; }
            public DateTime? Date { get; set; }
            public string Surah { get; set; }

            public int FromPage { get; set; }
            public int ToPage { get; set; }

            public List<AddDailyMemorizationMistakesDto>? DailyMemorizationMistakesDtos { get; set; }


    }



        public class UpadteDailyMemorizationMistakesDto
        {
            public int ID { get; set; }
            public int DailyMemorizationID { get; set; }
            public int MistakeTypeID { get; set; }
            public int MistakeCount { get; set; }
        }

}


