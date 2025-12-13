using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class CenterMarks
    {
        [Key]
        public int Id { get; set; }

        public int DailyMemorizationMarks{ get; set; }
        public int DailyReviewMarks { get; set; }

    }
}
