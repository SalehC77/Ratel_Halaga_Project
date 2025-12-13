using Ratel_Api.Features.MemorizationPaths.ManahjPathDto;

namespace Ratel_Api.Shared.Entities;

public  class MemorizationPath
{
    public int Id { get; set; }

    public string MemorizeFrom { get; set; }

    public string MemorizeTo { get; set; }

    public string Name { get; set; }

    public virtual ICollection<PathHalaqaRelationship> PathHalaqaRelationships { get; set; } = new List<PathHalaqaRelationship>();

    public static MemorizationPath Create(AddMemorizationPathDto dto)
    => new MemorizationPath
    {
        Name = dto.Name,
        MemorizeFrom = dto.MemorizeFrom,
        MemorizeTo = dto.MemorizeTo
    };
}
