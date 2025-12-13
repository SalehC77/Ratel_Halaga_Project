using Ratel_Api.Features.MistakeTypes.MistakeTypesDto;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities;

public class MistakeType
{

    public int Id { get; set; }

    [Required]
    [MaxLength(100)]

    public string Name { get; set; } = null!;  

    public decimal PenaltyPerMistake { get; set; }

    public ICollection<DailyMemorizationMistake> DailyMemorizationMistakes { get; set; } = new List<DailyMemorizationMistake>();
 

    public ICollection<DailyReviewMistake> DailyReviewMistakes { get; set; }= new List<DailyReviewMistake>();


    public ICollection<StudentExamMistake> ExamMistakes { get; set; }= new List<StudentExamMistake>();
    

    public static MistakeType Create(AddMistakeTypeDto dto)
        => new MistakeType
        {
            Name = dto.Name,
            PenaltyPerMistake = dto.PenaltyPerMistake
        };
}
