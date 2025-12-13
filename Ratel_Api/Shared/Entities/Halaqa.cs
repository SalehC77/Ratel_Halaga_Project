using Ratel_Api.Features.Halagas.HalagaDto;
using System.ComponentModel.DataAnnotations.Schema;


namespace Ratel_Api.Shared.Entities;

public partial class Halaqa
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Period { get; set; } = null!;
    [Column("TeacherId")]
    public int TeacherId { get; set; }

    public int AcademicYearId { get; set; }

    public int Capacity { get; set; }
    public HalaqaStatus Status { get; set; }

    public virtual AcademicYear AcademicYear { get; set; }

    public virtual ICollection<HalaqaManhaj> HalaqaManhajs { get; set; } = new List<HalaqaManhaj>();

    public virtual ICollection<PathHalaqaRelationship> PathHalaqaRelationships { get; set; } = new List<PathHalaqaRelationship>();

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();

    public virtual Teacher? Teacher { get; set; }
    public virtual ICollection<StudentAttendance>? StudentAttendances { get; } = new List<StudentAttendance>();

    public static Halaqa Create(AddHalaqaDto dto, int academicYearId)
    {
        return new Halaqa
        {
            Name = dto.Name,
            Period = dto.Period,
            TeacherId = dto.TeacherID,
            AcademicYearId = academicYearId,
            Status = dto.Status,
            Capacity=dto.Capacity,
        };
    }
}
