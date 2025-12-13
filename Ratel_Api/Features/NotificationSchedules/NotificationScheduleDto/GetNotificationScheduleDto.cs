namespace Ratel_Api.Features.NotificationSchedules.NotificationScheduleDto
{
    public class GetNotificationScheduleDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public byte DayOfWeek { get; set; }

        public TimeOnly TimeOfDay { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
