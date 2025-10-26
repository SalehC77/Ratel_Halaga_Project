namespace Ratel_Api.Dto.DailyReview
{
    public class ShowDailyReviewDto
    {
        public int Id { get; set; }
        public int StudentID { get; set; }
        public DateOnly? Date { get; set; }
        public string Surah { get; set; }
        public int FromNumber { get; set; }
        public int ToNumber { get; set; }
        public int StudentGrade { get; set; }
        public string Appreciation { get; set; }
        public List<DailyReviewMistakesDto>? MistakesDtos { get; set; }
    }

    public class DailyReviewMistakesDto
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
        public string MistakeTypeName { get; set; }
    }

}
