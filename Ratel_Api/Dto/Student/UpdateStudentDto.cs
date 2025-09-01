using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Student
{
    public class UpdateStudentDto : AddStudentDto
    {
        [Required]
        public int StudentId { get; set; }
    }
}
