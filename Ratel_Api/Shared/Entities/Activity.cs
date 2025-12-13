namespace Ratel_Api.Shared.Entities
{
    public class Activity
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<ActivityImage> Images { get; set; } = new List<ActivityImage>();
    }

}
