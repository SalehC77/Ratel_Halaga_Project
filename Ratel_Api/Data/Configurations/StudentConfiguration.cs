// Corrected StudentConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Student");

        builder.HasKey(e => e.StudentID);
        builder.Property(e => e.StudentID).HasColumnName("StudentID");

        builder.Property(e => e.CurrentEducationalLevel).HasMaxLength(100);
        builder.Property(e => e.EducationalQualification).HasMaxLength(100);
        builder.Property(e => e.BeginOfMemorize).HasMaxLength(50);
        builder.Property(e => e.MemorizationQuorum).HasMaxLength(50);
        builder.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
        builder.Property(e => e.ParentId).HasColumnName("ParentID");

        builder.HasOne(d => d.Halaqa)
             .WithMany(p => p.Students)
             .HasForeignKey(d => d.HalaqaId);

        builder.HasOne(d => d.Parent)
             .WithMany(p => p.Students)
             .HasForeignKey(d => d.ParentId)
             .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(d => d.Person)
               .WithMany(p => p.Students) 
               .HasForeignKey(d => d.PersonId);
    }
}