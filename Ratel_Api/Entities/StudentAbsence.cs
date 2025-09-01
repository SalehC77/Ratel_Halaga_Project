namespace Ratel_Api.Entities
{
    public class StudentAbsence
    {
        public string StudentName { get; set; } = null!;
        public string HalaqaName { get; set; } = null!;
        public int NumberOfAbsences { get; set; }
    }
}
