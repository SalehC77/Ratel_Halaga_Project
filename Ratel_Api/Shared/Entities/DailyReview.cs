using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public partial class DailyReview
    {
        public DailyReview() 
        {
            Mistakes = new HashSet<DailyReviewMistake>();
        }
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentID { get; set; }


        [Required]
        public DateOnly Date { get; set; }

        [Required]
        [MaxLength(50)]
        public string FromSurah { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string ToSurah { get; set; } = string.Empty;

        [Required]
        public int FromNumber { get; set; }

        [Required]
        public int ToNumber { get; set; }
        public decimal BaseScore { get; set; }
        public decimal FinalScore { get; set; }
        public decimal TotalPenalty { get; set; }


        public int? AppreciationId { get; set; }
        public Appreciation? Appreciation { get; set; } = null!;

        public ICollection<DailyReviewMistake> Mistakes { get; set; }
       
    }
}
