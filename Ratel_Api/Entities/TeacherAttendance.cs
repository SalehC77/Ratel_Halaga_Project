using Ratel_Api.enums;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class TeacherAttendance
{
    public int TeacherAttendanceId { get; set; }

    public int TeacherId { get; set; }

    public DateOnly Date { get; set; }

    public AttendanceStatus Status { get; set; } 

    public int? RecordedBy { get; set; }

    //public string? RecordedByNavigationId { get; set; }


    public virtual Teacher? Teacher { get; set; }
}
