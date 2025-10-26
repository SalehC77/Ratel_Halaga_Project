namespace Ratel_Api.Dto.DailyMemorization
{
    public class AddDailyMemorizationDto
    {
        public int StudentID { get; set; }
        public DateTime? Date { get; set; }
        public string Surah { get; set; }

        public int FromPage { get; set; }
        public int ToPage { get; set; }

        public List<AddDailyMemorizationMistakesDto>? DailyMemorizationMistakesDtos { get; set; }
       
      
    }
}


public class AddDailyMemorizationMistakesDto
{
    public int MistakeTypeID { get; set; }
    public int MistakeCount { get; set; }
}
