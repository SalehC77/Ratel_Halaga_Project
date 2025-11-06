using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class DailyReviewMistakes
    {
        [Key]
        public int Id { get; set; }

        public int DailyReviewID { get; set; }

        public int MistakeTypeID { get; set; }

        public int MistakeCount { get; set; }

        public virtual DailyReview DailyReview { get; set; } = null!;
        public virtual MistakeType MistakeType { get; set; } = null!;
    }
}
