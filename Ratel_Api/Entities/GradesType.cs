using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class GradesType
    {
        [Key]
        public int ID { get; set; }
        public int TypeName { get; set; }
        public ICollection<AppreciationAndGrades>? AppreciationAndGrades { get; set; }
    }
}
