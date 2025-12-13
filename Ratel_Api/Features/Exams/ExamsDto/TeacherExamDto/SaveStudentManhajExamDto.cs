namespace Ratel_Api.Features.Exams.ExamsDto.TeacherExamDto
{
    public class SaveStudentManhajExamDto
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }

        public decimal Degree { get; set; } 
        public string? Notes { get; set; }
    }

}
