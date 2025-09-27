using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Dto.NotificationSchedule
{
    public class AddNotificationScheduleDto
    {
        [Required(ErrorMessage = "UserId is required")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "DayOfWeek is required")]
        [Range(0, 6, ErrorMessage = "DayOfWeek must be between 0 (Sunday) and 6 (Saturday)")]
        public byte DayOfWeek { get; set; }

        [Required(ErrorMessage = "TimeOfDay is required")]
        public TimeOnly TimeOfDay { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
