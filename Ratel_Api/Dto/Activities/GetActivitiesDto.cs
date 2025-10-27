namespace Ratel_Api.Dto.ActivitiesImage
{
    public class GetActivitiesDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public List<string> Images { get; set; } = new();
    }
    }
}
