namespace Ratel_Api.Dto.ManahjPath
{
    public class UpdateMemorizationPathDto
    {
        public int PathId { get; set; }
        public string? MemorizeFrom { get; set; }
        public string? MemorizeTo { get; set; }
        public string? Name { get; set; }
    }
}
