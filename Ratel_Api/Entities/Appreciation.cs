using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public class Appreciation
    {
        [Key]
        public int Id { get; set; }
        public string AppreciationName { get; set; }
        public List<AppreciationAndGrades> Grades { get; set; }  

    }
}
