//using Hangfire;
//using Ratel_Api.Data;
//using Ratel_Api.Entities;

//namespace Ratel_Api.Helpers.Job_Scheduler
//{
//    public static class HangfireJobScheduler
//    {
//       public static void ScheduleNotificationJob(IServiceProvider services)
//        {
//            using var scope = services.CreateScope();
//            var db= scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

//            var schedules = db.NotificationSchedules.Where(a=>a.IsActive).ToList();
//         //   foreach (var schedule in schedules)
//         //   {
//         //       var cron = BuilderCronExpresion(schedule);
//         //       RecurringJob.AddOrUpdate<NotificationJob>(
//         //    $"notification-job-{schedule.Id}",
//         //    job => job.SendWeeklySummaries(CancellationToken.None),
//         //    cron
//         //);
//         //   }
//        }

//        private static string BuilderCronExpresion(NotificationSchedule schedule)
//        {
//            var day = schedule.DayOfWeek;

//            var time= schedule.TimeOfDay;

//            return $"{time.Minute} {time.Hour} * * {(int)day}";
//        }
//    }
//}
