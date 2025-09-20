using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class NotificationSchedule
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public byte DayOfWeek { get; set; }

    public TimeOnly TimeOfDay { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}
