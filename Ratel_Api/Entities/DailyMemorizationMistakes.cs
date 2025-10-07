using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class DailyMemorizationMistakes
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("DailyMemorization")]
        public int DailyMemorizationID { get; set; }
        [ForeignKey("MistakeType")]
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }

        public  virtual DailyMemorization? DailyMemorization { get; set; }
        public virtual MistakeType? MistakeType { get; set; }
    }
}
