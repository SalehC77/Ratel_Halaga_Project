using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using System.Reflection.Emit;

namespace Ratel_Api.Data.Configurations
{
    public class StudentAttendanceConfiguration : IEntityTypeConfiguration<StudentAttendance>
    {
        public void Configure(EntityTypeBuilder<StudentAttendance> builder)
        {
            builder.ToTable("StudentAttendance");

            builder.HasKey(e => e.StudentAttendanceId);

            builder.HasOne(x => x.Student)
                .WithMany(x => x.StudentAttendance)
                .HasForeignKey(x => x.StudentId)
                .IsRequired()        
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.halaqa)
               .WithMany(x => x.StudentAttendances)
               .HasForeignKey(x => x.HalaqaId)
                .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(sa => new { sa.HalaqaId, sa.StudentId, sa.date })
           .IsUnique() 
           .HasDatabaseName("UQ_StudentAttendance_Composite");
            var random = new Random();
            var attendanceList = new List<StudentAttendance>();

            var statuses = Enum.GetValues(typeof(AttendanceStatus)).Cast<AttendanceStatus>().ToArray();

            for (int i = 1; i <= 100; i++)
            {
                attendanceList.Add(new StudentAttendance
                {
                    StudentAttendanceId = i,
                    StudentId = i,
                    HalaqaId = random.Next(1, 11), // 1–10
                    date = DateOnly.FromDateTime(DateTime.Today.AddDays(-i)),
                    AttendanceStatus = statuses[random.Next(statuses.Length)]
                });
            }

            builder.HasData(attendanceList);


        }

    }
}
