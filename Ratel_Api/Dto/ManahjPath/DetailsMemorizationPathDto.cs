using Ratel_Api.Entities;

namespace Ratel_Api.Dto.ManahjPath
{
    public class DetailsMemorizationPathDto : GetMemorizationPathDto
    {
        public IEnumerable<int> HalaqaIds { get; set; } = new List<int>();
        public static DetailsMemorizationPathDto Create(MemorizationPath entity)
        => new DetailsMemorizationPathDto
        {
            PathId = entity.PathId,
            MemorizeFrom = entity.MemorizeFrom,
            MemorizeTo = entity.MemorizeTo,
            Name = entity.Name,
            HalaqaIds = entity.PathHalaqaRelationships?
                               .Select(r => r.HalaqaId)   
                               .ToList()
                           ?? new List<int>()
        };
    }
}
