using Ratel_Api.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace Ratel_Api.Dto.AppreciationAndGradesDto
{
    public class GetAppreciationAndGradesDto
    {
        public int ID { get; set; }
        public int AppreciationID { get; set; }
        public int GradeTypeID { get; set; }

        public decimal MinimumScore { get; set; }
        public decimal MaximumScore { get; set; }
        public static GetAppreciationAndGradesDto Create(AppreciationAndGrades entity)
        {
            return new GetAppreciationAndGradesDto
            {
                ID = entity.ID,
                AppreciationID = entity.AppreciationID,
                MinimumScore = entity.MinimumScore,
                MaximumScore = entity.MaximumScore
            };
        }

        public static readonly Expression<Func<AppreciationAndGrades, GetAppreciationAndGradesDto>> Selector =
            x => new GetAppreciationAndGradesDto
            {
                ID = x.ID,
                AppreciationID = x.AppreciationID,
                MinimumScore = x.MinimumScore,
                MaximumScore = x.MaximumScore
            };

        public static List<GetAppreciationAndGradesDto> CreateList(IEnumerable<AppreciationAndGrades> entities)
            => entities.Select(Create).ToList();
    }
}
