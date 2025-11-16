using Ratel_Api.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Dto.ManahjPath
{
    public class GetMemorizationPathDto
    {
        public int PathId { get; set; }
        public string MemorizeFrom { get; set; }
        public string MemorizeTo { get; set; }
        public string Name { get; set; }
        public static GetMemorizationPathDto Create(MemorizationPath entity)
        => new GetMemorizationPathDto
        {
            PathId = entity.PathId,
            MemorizeFrom = entity.MemorizeFrom,
            MemorizeTo = entity.MemorizeTo,
            Name = entity.Name
        };

        public static List<GetMemorizationPathDto> CreateList(IEnumerable<MemorizationPath> list)
            => list.Select(Create).ToList();

        public static readonly Expression<Func<MemorizationPath, GetMemorizationPathDto>> Selector =
            e => new GetMemorizationPathDto
            {
                PathId = e.PathId,
                MemorizeFrom = e.MemorizeFrom,
                MemorizeTo = e.MemorizeTo,
                Name = e.Name
            };
    }
}
