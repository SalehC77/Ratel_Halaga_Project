using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class AcademicYear
{
    public int AcademicYearId { get; set; }

    public string? AcademicYear1 { get; set; }

    public DateOnly? DateOfBeginYear { get; set; }

    public DateOnly? DateOfEndYear { get; set; }

    public bool? IsActive { get; set; }

    public DateOnly? StudentRegistrationSuspensionDate { get; set; }


    public virtual ICollection<Halaqa> Halaqas { get; set; } = new List<Halaqa>();
}
