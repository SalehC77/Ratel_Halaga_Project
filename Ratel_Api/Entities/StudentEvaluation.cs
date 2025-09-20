using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class StudentEvaluation
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public int TeacherId { get; set; }

    public DateOnly EvalDate { get; set; }

    public byte EvalType { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Student Student { get; set; } = null!;
}
