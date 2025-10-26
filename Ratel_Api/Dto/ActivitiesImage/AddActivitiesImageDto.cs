namespace Ratel_Api.Dto.ActivitiesImage
{
    public class AddActivitiesImageDto
    {
        public IFormFile ImageFile { get; set; } = null!;

        public string? Caption { get; set; }
    }
}
