using System.ComponentModel.DataAnnotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Entities
{
    public class Activity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<ActivityImage> Images { get; set; } = new List<ActivityImage>();
    }

}
