namespace Ratel_Api.Dto.Activities
{
    public class GetActivityDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<byte[]> Images { get; set; } = new();
        public DateTime CreatedAt { get; set; }
    }
}
