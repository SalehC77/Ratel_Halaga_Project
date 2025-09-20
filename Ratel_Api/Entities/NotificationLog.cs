using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class NotificationLog
{
    public int Id { get; set; }

    public int ParentId { get; set; }

    public int StudentId { get; set; }

    public int? ProgressSummaryId { get; set; }

    public string Channel { get; set; } = null!;

    public string MessageBody { get; set; } = null!;

    public DateTime? SentAt { get; set; }

    public string? DeliveryStatus { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; }
}
