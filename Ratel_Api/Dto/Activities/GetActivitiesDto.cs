using Ratel_Api.Entities;

namespace Ratel_Api.Dto.ActivitiesImage
{
    public class GetActivitiesDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public List<string>? Images { get; set; }

        public static GetActivitiesDto FromEntity(Activity activity)
        {
            if (activity == null)
                return null!;

            return new GetActivitiesDto
            {
                Id = activity.Id,
                Name = activity.Name,
                Description = activity.Description,
                Images = activity.Images?.Select(i => i.ImageUrl).ToList()
            };
        }
    }

}
