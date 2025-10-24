using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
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
                .WithMany(x => x.StudentAttendances)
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

        }
    }
}
