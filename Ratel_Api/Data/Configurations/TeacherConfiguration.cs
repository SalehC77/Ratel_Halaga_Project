// Corrected TeacherConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.ToTable("Teacher");

        builder.HasKey(e => e.TeacherId);
        builder.Property(e => e.TeacherId).HasColumnName("TeacherID");

        builder.Property(e => e.AmountOfMemorization).HasMaxLength(20);
        builder.Property(e => e.Courses).HasMaxLength(100);
        builder.Property(e => e.MaritalStatus).HasMaxLength(20);
        builder.Property(e => e.Idnumber).HasMaxLength(11);
        builder.Property(e => e.IsAdministrator);
        builder.Property(e => e.IsMojaz);
        builder.Property(e => e.EmployeeId).HasColumnName("EmployeeID");
        builder.Property(e => e.PersonId).HasColumnName("PersonID");

        builder.HasOne(d => d.Employee)
               .WithMany(p => p.Teachers)
               .HasForeignKey(d => d.EmployeeId);

        builder.HasOne(d => d.Person)
               .WithMany(p => p.Teachers)
               .HasForeignKey(d => d.PersonId);
    }
}