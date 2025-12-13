namespace Ratel_Api.Shared.Entities
{
    public class ActivityImage
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = null!;
        public int ActivityId { get; set; }
        public Activity Activity { get; set; } = null!;
    }
}
