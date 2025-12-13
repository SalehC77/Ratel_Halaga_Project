//using Microsoft.EntityFrameworkCore;
//using Ratel_Api.Data;
//using Ratel_Api.Entities;
//using Ratel_Api.Interfaces;

//namespace Ratel_Api.Helpers.Job_Scheduler
//{
//    public class NotificationJob
//    {
//       private readonly IWhatsAppService _whatsAppService;
//       private readonly ILogger<NotificationJob> _logger;
//       private readonly IServiceScopeFactory _serviceFactory;
//        public NotificationJob(IWhatsAppService whatsAppService, ILogger<NotificationJob> logger, IServiceScopeFactory serviceFactory)
//        {
//            _whatsAppService = whatsAppService;
//            _logger = logger;
//            _serviceFactory = serviceFactory;
//        }
       //public async Task SendWeeklySummaries(CancellationToken ct)
       //{
       //    try
       //    {
       //        using var scope = _serviceFactory.CreateScope();
       //        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

       //         var now = DateTime.UtcNow;
       //         _logger.LogInformation("Running NotificationJob at {time}", now);
       //         var parents = await db.Parents.ToListAsync(ct);
       //         //foreach (var parent in parents)
       //         //{
       //         //    var summaries = await db.StudentProgressSummaries
       //         //        .Where(sp => sp.StudentId == parent.ParentId && sp.SummaryDate >= now.Date.AddDays(-7))
       //         //        .ToListAsync(ct);

       //         //    if (!summaries.Any()) continue;

       //         //    var message = $"Hello {parent.Name}, here’s the weekly summary:\n";
       //         //    foreach (var summary in summaries)
       //         //    {
       //         //        message += $"- Memorized {summary.Memorizedfrom} → {summary.MemorizedTo}\n" +
       //         //                   $"- Review {summary.ReviewFrom} → {summary.ReviewTo}\n" +
       //         //                   $"- Exam: {summary.ExamResult}\n";
       //         //    }

       //         //    var sent = await _whatsAppService.SendMessageAsync(parent.WhatsUpNumber, message, ct);

       //         //    db.NotificationLogs.Add(new NotificationLog
       //         //    {
       //         //        ParentId = parent.ParentId,
       //         //        //StudentId = parent., // adjust if needed
       //         //        ProgressSummaryId = summaries.Last().Id,
       //         //        MessageBody = message,
       //         //        SentAt = sent ? DateTime.UtcNow : null,
       //         //        DeliveryStatus = sent ? "Sent" : "Failed"
       //         //    });
       //         //}

//                await db.SaveChangesAsync(ct);
//            }catch(Exception ex) { }


//    }   }
//}
