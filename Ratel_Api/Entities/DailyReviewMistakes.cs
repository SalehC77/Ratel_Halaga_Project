using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class DailyReviewMistakes
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("DailyReview")]
        public int DailyReviewID { get; set; }
        [ForeignKey("MistakeType")]
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }

        public virtual DailyReview? DailyReview { get; set; }
        public virtual MistakeType? MistakeType { get; set; }
    }
}
