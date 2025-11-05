namespace Ratel_Api.Dto.DailyMemorizations
{
    public class GetDailyMemorizationDetailsDto : GetDailyMemorizationDto
    {
        public List<DailyMemorizationMistakeDto> Mistakes { get; set; } = new();
    }
}
