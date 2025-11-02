using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
using Ratel_Api.enums;
using System;

namespace Ratel_Api.Data.Configurations
{
    public class TeacherAttendanceConfiguration : IEntityTypeConfiguration<TeacherAttendance>
    {
        public void Configure(EntityTypeBuilder<TeacherAttendance> builder)
        {
            builder.ToTable("TeacherAttendance");

            builder.HasKey(e => e.TeacherAttendanceId);
            builder.Property(e => e.TeacherAttendanceId).HasColumnName("TeacherAttendanceID");

            builder.Property(e => e.TeacherId).HasColumnName("TeacherID");
            builder.Property(e => e.Date).HasColumnType("date");
            builder.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(true);
            builder.Property(e => e.RecordedBy).HasColumnName("RecordedBy");
            var random = new Random();
            var teacherAttendances = new List<TeacherAttendance>();
            var statuses = Enum.GetValues(typeof(AttendanceStatus)).Cast<AttendanceStatus>().ToArray();

            for (int i = 1; i <= 100; i++)
            {
                teacherAttendances.Add(new TeacherAttendance
                {
                    TeacherAttendanceId = i,
                    TeacherId = i, // Matches seeded Teachers (1–100)
                    Date = DateOnly.FromDateTime(DateTime.Today.AddDays(-i)),
                    Status = statuses[random.Next(statuses.Length)],
                    RecordedBy = random.Next(1, 11) // Example: 1–10 admin users
                });
            }

            builder.HasData(teacherAttendances);

        }
    }
}
