using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities
{
    public partial class DailyMeorization
    {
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
        public decimal Penalty { get; set; }
        public decimal FinalScore { get; set; }

        public int AppreciationID { get; set; }


        public virtual Student Student { get; set; } = null!;

        public List<DailyReviewMistakes>? DailyReviewMistakes { get; set; }
    }
}

