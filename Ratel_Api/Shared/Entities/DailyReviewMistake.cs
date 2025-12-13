using System.ComponentModel.DataAnnotations;
namespace Ratel_Api.Shared.Entities
{
    public class DailyReviewMistake
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DailyReviewId { get; set; }
        public DailyReview DailyReview { get; set; } = null!;

        [Required]
        public int MistakeTypeId { get; set; }
        public MistakeType MistakeType { get; set; } = null!;

        public int Count { get; set; }
    }
}
