namespace Ratel_Api.Shared.Entities;

public partial class AcademicYear
{
    public int Id { get; set; }


    public DateOnly DateOfBeginYear { get; set; }

    public DateOnly DateOfEndYear { get; set; }

    public bool IsActive { get; set; }

    public DateOnly StudentRegistrationSuspensionDate { get; set; }


    public virtual ICollection<Halaqa> Halaqas { get; set; } = new List<Halaqa>();
}
