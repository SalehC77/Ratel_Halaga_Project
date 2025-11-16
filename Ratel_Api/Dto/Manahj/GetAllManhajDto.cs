using Ratel_Api.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Dto.Manahj
{
    public class GetAllManhajDto
    {
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public string? AuthorName { get; set; }
        public string? TargetAudionce { get; set; }
        public static readonly Expression<Func<Manhaj, GetAllManhajDto>> Selector =
        m => new GetAllManhajDto
        {
            Name = m.Name,
            Picture = m.Picture,
            TargetAudionce = m.TargetAudionce,
            AuthorName = m.AuthorName
        };

        public static GetAllManhajDto Create(Manhaj m) => new()
        {
            Name = m.Name,
            Picture = m.Picture,
            TargetAudionce = m.TargetAudionce,
            AuthorName = m.AuthorName
        };


    }
}
