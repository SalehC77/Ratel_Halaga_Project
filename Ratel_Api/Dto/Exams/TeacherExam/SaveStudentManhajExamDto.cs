namespace Ratel_Api.Dto.Exams.TeacherExam
{
    public class SaveStudentManhajExamDto
    {
        public int ExamId { get; set; }
        public int StudentId { get; set; }

        public decimal Degree { get; set; } 
        public string? Notes { get; set; }
    }

}
