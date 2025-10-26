namespace Ratel_Api.Dto.ActivitiesImage
{
    public class GetActivitiesImageDto
    {
        public int ActivityImageId { get; set; }

        public string ImageUrl { get; set; } = null!;

        public string? Caption { get; set; }

        public DateOnly? UploadedAt { get; set; }
    }
}
