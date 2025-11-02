using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public  class Teacher
{
    public int TeacherId { get; set; }

    public string AmountOfMemorization { get; set; } = null!;

    public string? UserId { get; set; }

    public int? PersonId { get; set; }

    [MaxLength(100)]
    public string JobTitle { get; set; }

    public string Education { get; set; }

    public string Experience { get; set; }

    public string Courses { get; set; }

    [MaxLength(10)]
    public string NationalId { get; set; }

    [MaxLength(50)]
    public string MaritalStatus { get; set; }

    [MaxLength(50)]
    public string MemorizationLevel { get; set; }

    [MaxLength(20)]
    public string PassportNumber { get; set; }

    public bool IsMojaz { get; set; } = false;

    public virtual ICollection<Halaqa> Halaqas { get; set; } = new List<Halaqa>();

    public virtual Person? Person { get; set; }

    public virtual ICollection<TeacherAttendance> TeacherAttendances { get; set; } = new List<TeacherAttendance>();

}