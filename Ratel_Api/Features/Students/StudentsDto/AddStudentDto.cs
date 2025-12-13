using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.StudentsDto
{
    public class AddStudentDto
    {
        [Required]
        [StringLength(25, MinimumLength = 7)]
        public string Name { get; set; }

        public DateTime? BirthDate { get; set; }

        [RegularExpression(@"^7\d{8}$")]
        public string? PhoneNumber { get; set; }

        [Required]
        [StringLength(30)]
        public string Address { get; set; }
        public string BeginOfMemorize { get; set; }

        [Required]
        [StringLength(30)]
        public string CurrentEducationalLevel { get; set; }

        [StringLength(50)]
        public string? EducationalQualification { get; set; }

        [Required]
        public int HalaqaId { get; set; }
        public int ParentId { get; set; }

        public bool AddNewParent { get; set; }
        public NewParentDto? NewParent { get; set; }
    }
}
