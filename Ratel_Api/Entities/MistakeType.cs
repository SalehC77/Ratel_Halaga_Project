using Ratel_Api.Dto.MistakeTypes;

using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public class MistakeType
{
    public MistakeType()
    {
        DailyMemorizationMistakes = new List<DailyMemorizationMistake>();
        DailyReviewMistakes = new List<DailyReviewMistake>();
        ExamMistakes = new List<ExamMistake>();
    }
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]

    public string Name { get; set; } = null!;  

    public decimal PenaltyPerMistake { get; set; }

    public ICollection<DailyMemorizationMistake> DailyMemorizationMistakes { get; set; }
 

    public ICollection<DailyReviewMistake> DailyReviewMistakes { get; set; }


    public ICollection<ExamMistake> ExamMistakes { get; set; }


    public static MistakeType Create(AddMistakeTypeDto dto)
        => new MistakeType
        {
            Name = dto.Name,
            PenaltyPerMistake = dto.PenaltyPerMistake
        };
}
