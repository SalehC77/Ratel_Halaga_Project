using Ratel_Api.Entities;

namespace Ratel_Api.Dto.DailyMemorizations
{
    public class DailyMemorizationMistakesDto
    {
        public int ID { get; set; }
        public int DailyMemorizationID { get; set; }
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }
        public string MistakeTypeName { get; set; }
        public static DailyMemorizationMistakesDto FromEntity(DailyMemorizationMistakes x)
        {
            return new DailyMemorizationMistakesDto
            {
                ID = x.ID,
                DailyMemorizationID = x.DailyMemorizationID,
                MistakeTypeID = x.MistakeTypeID,
                MistakeCount = x.MistakeCount,
                MistakeTypeName = x.MistakeType?.Name ?? string.Empty
            };
        }
    }
}
