using System.ComponentModel.DataAnnotations;
using static Ratel_Api.Helpers.Routing;

namespace Ratel_Api.Entities
{
    public class Activity
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم النشاط مطلوب")]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "تاريخ النهاية مطلوب")]
        public DateTime EndDate { get; set; }

        public int? NumberOfParticipants { get; set; }

     
        public string? SupervisorId { get; set; }
        public AppUser? Supervisor { get; set; }

  
        public string? Location { get; set; }

        public string? ActivityType { get; set; }

        public string? ImageUrl { get; set; }

        public string? Status { get; set; } = "نشط";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }


    }

}
