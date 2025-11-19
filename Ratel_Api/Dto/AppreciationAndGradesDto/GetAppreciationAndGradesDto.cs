using Ratel_Api.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Dto.AppreciationAndGradesDto
{
    public class GetAppreciationAndGradesDto
    {
        public int Id { get; set; }
        public int AppreciationId { get; set; }
        public int GradeTypeId { get; set; }

        public decimal MinimumScore { get; set; }
        public decimal MaximumScore { get; set; }
        public static GetAppreciationAndGradesDto Create(AppreciationAndGrades entity)
        {
            return new GetAppreciationAndGradesDto
            {
                Id = entity.Id,
                AppreciationId = entity.AppreciationId,
                MinimumScore = entity.MinimumScore,
                MaximumScore = entity.MaximumScore
            };
        }

        public static readonly Expression<Func<AppreciationAndGrades, GetAppreciationAndGradesDto>> Selector =
            x => new GetAppreciationAndGradesDto
            {
                Id = x.Id,
                AppreciationId = x.AppreciationId,
                MinimumScore = x.MinimumScore,
                MaximumScore = x.MaximumScore
            };

        public static List<GetAppreciationAndGradesDto> CreateList(IEnumerable<AppreciationAndGrades> entities)
            => entities.Select(Create).ToList();
    }
}
