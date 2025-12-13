using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities
{
    public class DailyMemorizationMistake
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int DailyMemorizationId { get; set; }
        public DailyMemorization DailyMemorization { get; set; } = null!;

        [Required]
        public int MistakeTypeId { get; set; }
        public MistakeType MistakeType { get; set; } = null!;

        public int Count { get; set; }  
    }
}
