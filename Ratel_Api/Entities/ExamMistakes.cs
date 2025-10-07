using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities
{
    public class ExamMistakes
    {
        [Key]
        public int ID { get; set; }
        [ForeignKey("Exam")]
        public int ExamID { get; set; }
        [ForeignKey("MistakeType")]
        public int MistakeTypeID { get; set; }
        public int MistakeCount { get; set; }

        public virtual Exam? Exam { get; set; }
        public virtual MistakeType? MistakeType { get; set; }
    }
}
