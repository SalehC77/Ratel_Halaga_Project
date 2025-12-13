using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Features.MemorizationPaths.ManahjPathDto
{
    public class DetailsMemorizationPathDto : GetMemorizationPathDto
    {
        public IEnumerable<int> HalaqaIds { get; set; } = new List<int>();
        public static DetailsMemorizationPathDto Create(MemorizationPath entity)
        => new DetailsMemorizationPathDto
        {
            PathId = entity.Id,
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
