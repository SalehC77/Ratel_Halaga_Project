namespace Ratel_Api.Dto.Manahj
{
    public class DetailsManhajDto : GetManhajDto
    {
        public IEnumerable<int> HalaqaIds { get; set; }
    }
}