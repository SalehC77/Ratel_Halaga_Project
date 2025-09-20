using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class MistakeType
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<EvaluationMistake> EvaluationMistakes { get; set; } = new List<EvaluationMistake>();
}
