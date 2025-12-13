using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.StudentsDto
{
    public class UpdateStudentDto : AddStudentDto
    {
        [Required]
        public int StudentId { get; set; }
    }
}
