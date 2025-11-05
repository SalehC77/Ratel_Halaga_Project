using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Dto.AppreciationAndGradesDto
{
    public class GetAppreciationAndGradesDto
    {
        public int ID { get; set; }
        public int AppreciationID { get; set; }
        public int GradeTypeID { get; set; }

        public decimal MinimumScore { get; set; }
        public decimal MaximumScore { get; set; }
    }
}
