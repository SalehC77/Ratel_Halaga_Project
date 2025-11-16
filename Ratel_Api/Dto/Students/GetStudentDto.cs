using Ratel_Api.Entities;

namespace Ratel_Api.Dto.Students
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
                Name = s.Person?.FullName ?? "غير محدد",
                HalaqaName = s.Halaqa?.Name,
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
