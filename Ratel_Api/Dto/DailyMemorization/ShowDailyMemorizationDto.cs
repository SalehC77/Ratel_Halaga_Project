namespace Ratel_Api.Dto.DailyMemorization
{
    public class ShowDailyMemorizationDto
    {
        public int Id { get; set; }
        public int StudentID { get; set; }
        public DateTime? Date { get; set; }
        public string Surah { get; set; }
        public int FromPage { get; set; }
        public int ToPage { get; set; }
        public int StudentGrade { get; set; }
        public string Appreciation { get; set; }
        public List<DailyMemorizationMistakesDto>? DailyMemorizationMistakesDtos { get; set; }
    }

    public class DailyMemorizationMistakesDto
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
        public string MistakeTypeName { get; set; }
    }

}
