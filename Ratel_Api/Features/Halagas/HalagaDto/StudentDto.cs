namespace Ratel_Api.Features.Halagas.HalagaDto
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string Name { get; set; }

        public int SessionsAttended { get; set; }          
        public decimal AttendancePercentage { get; set; }  
        public int MemorizedPages { get; set; }     
        
    }


}
