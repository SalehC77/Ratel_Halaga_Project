using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class ExamType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public ICollection<Exam>? exams { get; set; }
}
