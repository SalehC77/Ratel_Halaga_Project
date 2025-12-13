using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class DailyMemorization
    {
        public DailyMemorization()
        {
            Mistakes = new List<DailyMemorizationMistake>();
        }
        [Key]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }
        public Student Student { get; set; } = null!;

        [Required]
        public DateTime Date { get; set; }

        [Required, MaxLength(50)]
        public string FromSurah { get; set; } = string.Empty;

        [Required, MaxLength(50)]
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

        public ICollection<DailyMemorizationMistake> Mistakes { get; set; }
    }
}

