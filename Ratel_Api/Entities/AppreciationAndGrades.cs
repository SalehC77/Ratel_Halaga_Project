using Ratel_Api.Dto.AppreciationAndGradesDto;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public partial class AppreciationAndGrades
    {
        [Key]
        public int Id { get; set; }

        public int AppreciationId { get; set; }



        [Range(0, 100)]
        public decimal MinimumScore { get; set; }

        [Range(0, 100)]
        public decimal MaximumScore { get; set; }


        public  Appreciation Appreciation { get; set; }

        public static AppreciationAndGrades Create(AddAppreciationAndGradesDto dto)
        {
            return new AppreciationAndGrades
            {
                AppreciationId = dto.AppreciationId,
                MinimumScore = dto.MinimumScore,
                MaximumScore = dto.MaximumScore
            };
        }

    }
}
