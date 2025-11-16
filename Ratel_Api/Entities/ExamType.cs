using Ratel_Api.Dto.ExamTypes;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class ExamType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Degree { get; set; }
    public ICollection<Exam>? exams { get; set; }

    public static ExamType Create(AddExamTypeDto dto, int? idOverride = null)
    {
        return new ExamType
        {
            Name = dto.Name,
            Degree = dto.Degree
        };
    }
}
