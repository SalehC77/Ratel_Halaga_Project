namespace Ratel_Api.Dto.Halaga
{
    public class DetailsHalaqaDto
    {
        public int HalaqaId { get; set; }
        public string Name { get; set; }
        public int Period { get; set; }
        public string TeacherName { get; set; }
        public string AcademicYearName { get; set; }

        public List<ManhajDto> Manhajs { get; set; } = new();
        public List<PathDto> Paths { get; set; } = new();
        public List<StudentDto> Students { get; set; } = new();
    }
}
