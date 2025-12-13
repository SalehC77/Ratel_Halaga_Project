using Ratel_Api.Shared.Entities;
using System.Linq.Expressions;

namespace Ratel_Api.Features.AppreciationGrades.AppreciationAndGradesDto
{
    public class GetAppreciationGradeDto
    {
        public int Id { get; set; }
        public int AppreciationId { get; set; }
        public decimal MinimumScore { get; set; }
        public decimal MaximumScore { get; set; }

        public static GetAppreciationGradeDto Create(AppreciationAndGrade g)
            => new GetAppreciationGradeDto
            {
                Id = g.Id,
                AppreciationId = g.AppreciationId,
                MinimumScore = g.MinimumScore,
                MaximumScore = g.MaximumScore
            };

        public static readonly Expression<Func<AppreciationAndGrade, GetAppreciationGradeDto>> Selector =
            g => new GetAppreciationGradeDto
            {
                Id = g.Id,
                AppreciationId = g.AppreciationId,
                MinimumScore = g.MinimumScore,
                MaximumScore = g.MaximumScore
            };
    }
}
