namespace Ratel_Api.Entities
{
    public class OvercrowdedHalaqa
    {
        public string HalaqaName { get; set; }= null!;
        public string TeacherName { get; set; } = null!;
        public int NumberOfStudents { get; set; }
        public int Capacity { get; set; }
        public string Notes { get; set; } = null!;
    }
}
