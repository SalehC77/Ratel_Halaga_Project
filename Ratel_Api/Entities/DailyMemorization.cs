using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System;


namespace Ratel_Api.Entities
{
    public partial class DailyMemorization
    {
        [Key]
        public int Id { get; set; }
        public int StudentID { get; set; }
        public DateTime Date { get; set; }


        public string Surah { get; set; }
        public int FromSurah { get; set; }
        public int ToSurah { get; set; }

        public decimal BaseScore { get; set; }
        public decimal Penalty { get; set; }
        public decimal FinalScore { get; set; }



        public int AppreciationID { get; set; }
        public string AppreciationName { get; set; }


        public int StudentGrade { get; set; }

        public virtual Student Student { get; set; } = null!;


        public ICollection<DailyMemorizationMistakes>? DailyMemorizationMistakes { get; set; }
    }
}