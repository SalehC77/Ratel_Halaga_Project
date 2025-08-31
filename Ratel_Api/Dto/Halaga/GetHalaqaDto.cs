namespace Ratel_Api.Dto.Halaga
{
    public class GetHalaqaDto
    {
        public int HalaqaId { get; set; }
        public string Name { get; set; }
        public string Period { get; set; }
        public string TeacherName { get; set; }
        public IEnumerable<string> Paths { get; set; }
        public IEnumerable<string> Manhajs { get; set; }
    }
}
