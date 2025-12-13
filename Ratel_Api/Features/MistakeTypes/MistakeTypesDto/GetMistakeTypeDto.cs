using Ratel_Api.Shared.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Features.MistakeTypes.MistakeTypesDto
{
    public class GetMistakeTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Degree { get; set; }
        public static GetMistakeTypeDto Create(MistakeType m)
        => new GetMistakeTypeDto
        {
            Id = m.Id,
            Name = m.Name ?? string.Empty,
            Degree = m.PenaltyPerMistake
        };

        public static List<GetMistakeTypeDto> CreateList(IEnumerable<MistakeType> list)
            => list.Select(Create).ToList();

        public static readonly Expression<Func<MistakeType, GetMistakeTypeDto>> Selector =
            m => new GetMistakeTypeDto
            {
                Id = m.Id,
                Name = m.Name,
                Degree = m.PenaltyPerMistake
            };
    }
}
