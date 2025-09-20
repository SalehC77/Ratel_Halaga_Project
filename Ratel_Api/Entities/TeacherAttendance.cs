using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class TeacherAttendance
{
    public int TeacherAttendanceId { get; set; }

    public int? TeacherId { get; set; }

    public DateOnly Date { get; set; }

    public string Status { get; set; } = null!;

    public int? RecordedBy { get; set; }

    public string? RecordedByNavigationId { get; set; }

    public virtual AspNetUser? RecordedByNavigation { get; set; }

    public virtual Teacher? Teacher { get; set; }
}
