using Ratel_Api.Entities;

namespace Ratel_Api.Dto.Activities
{
    public class GetActivityDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<byte[]> Images { get; set; } = new();

        public static GetActivityDetailsDto FromEntity(Activity activity, string imagePath)
        {
            if (activity == null)
                return null!;

            return new GetActivityDetailsDto
            {
                Id = activity.Id,
                Name = activity.Name,
                Description = activity.Description,
                Images = activity.Images
                    .Select(i =>
                    {
                        var filePath = Path.Combine(imagePath, Path.GetFileName(i.ImageUrl));
                        return File.Exists(filePath)
                            ? File.ReadAllBytes(filePath)
                            : Array.Empty<byte>();
                    })
                    .ToList()
            };
        }
    }

}
