namespace Ratel_Api.Dto.ActivitiesImage
{
    public class UpdateActivitiesDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public List<IFormFile>? NewImages { get; set; } = new();
    }
}
