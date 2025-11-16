using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.Students
{
    public class UpdateStudentDto : AddStudentDto
    {
        [Required]
        public int StudentId { get; set; }
    }
}
