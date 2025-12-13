using Ratel_Api.Features.AppreciationGrades.AppreciationAndGradesDto;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public partial class AppreciationAndGrade
    {
        [Key]
        public int Id { get; set; }

        public int AppreciationId { get; set; }

        [Range(0, 100)]
        public decimal MinimumScore { get; set; }

        [Range(0, 100)]
        public decimal MaximumScore { get; set; }

        public Appreciation Appreciation { get; set; }

        public static AppreciationAndGrade Create(AddAppreciationAndGradesDto dto)
        {
            return new AppreciationAndGrade
            {
                AppreciationId = dto.AppreciationId,
                MinimumScore = dto.MinimumScore,
                MaximumScore = dto.MaximumScore
            };
        }
    }

}
