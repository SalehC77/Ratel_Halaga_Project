using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class AppreciationAndGrades
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Appreciation")]
        public int AppreciationID { get; set; }
        [ForeignKey("GradesType")]
        public int GradeTypeID { get; set; }

        public int MinimumScore { get; set; }
        public int MaximumScore { get; set; }

        public virtual GradesType? GradesType { get; set; }
        public virtual Appreciation? Appreciation { get; set; }
    }
}
