namespace Ratel_Api.Dto.Student
{
    public class GetStudentDto
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? CurrentEducationalLevel { get; set; }
        public string? EducationalQualification { get; set; }
        public int HalaqaId { get; set; }
        public int? ParentId { get; set; }

        public string? HalaqaName { get; set; }
        public string? ParentName { get; set; }
    }
}
