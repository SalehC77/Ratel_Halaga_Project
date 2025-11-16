using Ratel_Api.Dto.MistakeTypes;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class MistakeType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public decimal Degree { get; set; } 

    public ICollection<DailyReviewMistakes>? DailyReviewMistakes { get; set; }
    public ICollection<ExamMistakes>? ExamMistakes { get; set; }
    public static MistakeType Create(AddMistakeTypeDto dto)
    => new MistakeType
    { 
        Name = dto.Name,
        Degree = dto.Degree
    };

}
