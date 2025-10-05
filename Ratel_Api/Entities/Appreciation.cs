using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class Appreciation
    {
        [Key]
        public int ID { get; set; }
        public string AppreciationName { get; set; }

        public ICollection<AppreciationAndGrades>? AppreciationAndGrades { get; set; }
    }
}
