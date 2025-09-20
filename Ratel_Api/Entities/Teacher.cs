using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public string Idnumber { get; set; } = null!;

    public string? Courses { get; set; }

    public string MaritalStatus { get; set; } = null!;

    public bool IsAdministrator { get; set; }

    public bool IsMojaz { get; set; }

    public string AmountOfMemorization { get; set; } = null!;

    public string? UserId { get; set; }

    public int? PersonId { get; set; }

    public int? EmployeeId { get; set; }

    public virtual Employee? Employee { get; set; }

    public virtual ICollection<Halaqa> Halaqas { get; set; } = new List<Halaqa>();

    public virtual Person? Person { get; set; }

    public virtual ICollection<TeacherAttendance> TeacherAttendances { get; set; } = new List<TeacherAttendance>();

    public virtual AspNetUser? User { get; set; }
}
