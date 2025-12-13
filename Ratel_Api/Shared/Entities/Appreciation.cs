using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class Appreciation
    {
        [Key]
        public int Id { get; set; }
        public string AppreciationName { get; set; }
        public List<AppreciationAndGrade> Grades { get; set; }  

    }
}
