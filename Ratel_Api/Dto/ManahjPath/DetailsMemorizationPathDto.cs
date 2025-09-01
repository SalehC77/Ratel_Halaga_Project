namespace Ratel_Api.Dto.ManahjPath
{
    public class DetailsMemorizationPathDto : GetMemorizationPathDto
    {
        public IEnumerable<int> HalaqaIds { get; set; } = new List<int>();
    }
}
