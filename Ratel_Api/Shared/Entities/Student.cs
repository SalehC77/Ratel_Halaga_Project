using Ratel_Api.Dto.StudentsDto;

namespace Ratel_Api.Shared.Entities;

public  class Student
{
    public int Id { get; set; }
    public string StudentName { get; set; }

    public string CurrentEducationalLevel { get; set; }

    public string EducationalQualification { get; set; }

    public int HalaqaId { get; set; }

    public int ParentId { get; set; }

    public string BeginOfMemorize { get; set; }


    public int CurrentMemorizedJuz { get; set; }

    public int PersonId { get; set; }


    public DateTime CreatedAt { get; set; }
    public virtual Halaqa Halaqa { get; set; } = null!;


    public virtual Parent Parent { get; set; }

    public virtual Person Person { get; set; }
    public ICollection<DailyReview>? dailyReviews { get; set; }
    public ICollection<Exam>? exams { get; set; }
    public ICollection<StudentAttendance>? StudentAttendance { get; set; }
    public ICollection<Manhaj>? Manhajs { get; set; }
    public static Student Create(AddStudentDto dto, int? parentId)
    {
        var student = new Student
        {
            StudentName = dto.Name,
            CurrentEducationalLevel = dto.CurrentEducationalLevel,
            EducationalQualification = dto.EducationalQualification ?? string.Empty,
            HalaqaId = dto.HalaqaId,
            ParentId = parentId ?? 0, 
            CreatedAt = DateTime.UtcNow,
            BeginOfMemorize=dto.BeginOfMemorize,

            Person = new Person
            {
                FullName = dto.Name,
                BirthDate = dto.BirthDate,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            }
        };

        return student;
    }
    public void Update(UpdateStudentDto dto, int? parentId)
    {
         StudentName = dto.Name ?? StudentName;
        CurrentEducationalLevel = dto.CurrentEducationalLevel ?? CurrentEducationalLevel;
        EducationalQualification = dto.EducationalQualification ?? string.Empty;
        HalaqaId = dto.HalaqaId;
        ParentId = parentId ?? ParentId;

        if (Person != null)
        {
            Person.FullName = dto.Name ?? StudentName;
            Person.BirthDate = dto.BirthDate ?? Person.BirthDate;
            Person.PhoneNumber = dto.PhoneNumber ?? Person.PhoneNumber;
            Person.Address = dto.Address?? Person.Address;
        }
    }


}
