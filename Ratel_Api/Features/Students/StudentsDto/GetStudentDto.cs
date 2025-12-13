using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Dto.StudentsDto
{
    public class GetStudentDto
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string CurrentEducationalLevel { get; set; }
        public string EducationalQualification { get; set; }
        public int HalaqaId { get; set; }
        public int ParentId { get; set; }

        public string HalaqaName { get; set; }
        public string ParentName { get; set; }

        public static T Create<T>(Student s) where T : GetStudentDto, new()
        {
            return new T
            {
                StudentId = s.Id, 
                Name = s.Person?.FullName ?? s.StudentName ?? "غير محدد",

                BirthDate = s.Person?.BirthDate ?? default,  
                PhoneNumber = s.Person?.PhoneNumber ?? string.Empty,
                Address = s.Person?.Address ?? string.Empty,

                CurrentEducationalLevel = s.CurrentEducationalLevel,
                EducationalQualification = s.EducationalQualification ?? string.Empty,

                HalaqaId = s.HalaqaId,
                ParentId = s.ParentId,

                HalaqaName = s.Halaqa?.Name ?? string.Empty,
                ParentName = s.Parent?.Name ?? string.Empty
            };
        }

        public static GetStudentDto Create(Student s) => Create<GetStudentDto>(s);

        public static List<T> CreateList<T>(IEnumerable<Student> students)
            where T : GetStudentDto, new()
            => students.Select(Create<T>).ToList();

        public static List<GetStudentDto> CreateList(IEnumerable<Student> students)
            => CreateList<GetStudentDto>(students);
    }

}
