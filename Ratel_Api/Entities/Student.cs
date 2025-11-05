using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public  class Student
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }

    public string? CurrentEducationalLevel { get; set; }

    public string? EducationalQualification { get; set; }

    public int HalaqaId { get; set; }

    public int? ParentId { get; set; }

    public string? BeginOfMemorize { get; set; }

    public string? MemorizationQuorum { get; set; }

    public int CurrentMemorizedJuz { get; set; }

    public int? PersonId { get; set; }


    public DateTime CreatedAt { get; set; }
    public virtual Halaqa Halaqa { get; set; } = null!;


    public virtual Parent? Parent { get; set; }

    public virtual Person? Person { get; set; }
    public ICollection<DailyMemorization>? dailyMemorizations { get; set; }
    public ICollection<DailyReview>? dailyReviews { get; set; }
    public ICollection<Exam>? exams { get; set; }
    public ICollection<StudentAttendance>? StudentAttendance { get; set; }
    public ICollection<Manhaj>? Manhajs { get; set; }


}
