using Ratel_Api.Dto.AppreciationAndGradesDto;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public partial class AppreciationAndGrades
    {
        [Key]
        public int ID { get; set; }

        public int AppreciationID { get; set; }


        public decimal MinimumScore { get; set; }
        public decimal MaximumScore { get; set; }


        public  Appreciation? Appreciation { get; set; }

        public static AppreciationAndGrades Create(AddAppreciationAndGradesDto dto)
        {
            return new AppreciationAndGrades
            {
                AppreciationID = dto.AppreciationID,
                MinimumScore = dto.MinimumScore,
                MaximumScore = dto.MaximumScore
            };
        }

    }
}
