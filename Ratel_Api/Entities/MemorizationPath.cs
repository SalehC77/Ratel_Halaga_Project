using Ratel_Api.Dto.ManahjPath;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public  class MemorizationPath
{
    public int PathId { get; set; }

    public string? MemorizeFrom { get; set; }

    public string? MemorizeTo { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<PathHalaqaRelationship> PathHalaqaRelationships { get; set; } = new List<PathHalaqaRelationship>();

    public static MemorizationPath Create(AddMemorizationPathDto dto)
    => new MemorizationPath
    {
        Name = dto.Name,
        MemorizeFrom = dto.MemorizeFrom,
        MemorizeTo = dto.MemorizeTo
    };
}
