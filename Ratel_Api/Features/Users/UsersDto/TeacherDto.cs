using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Features.Users.Users
{
    public class TeacherDto
    {
        public int TeacherId { get; set; }
        public string AmountOfMemorization { get; set; }
        [MaxLength(100)]
        public string JobTitle { get; set; }

        public string Education { get; set; }

        public string Experience { get; set; }

        public string Courses { get; set; }

        [MaxLength(10)]
        public string NationalId { get; set; }

        [MaxLength(50)]
        public string MaritalStatus { get; set; }

        [MaxLength(50)]
        public string MemorizationLevel { get; set; }

        [MaxLength(20)]
        public string PassportNumber { get; set; }

        public bool IsMojaz { get; set; } = false;
    }
}
