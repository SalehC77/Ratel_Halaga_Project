using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ratel_Api.Entities;
using Ratel_Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Ratel_Api.Data;

public  class ApplicationDbContext : IdentityDbContext<AppUser>
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
             : base(options)
    {
    }

    public virtual DbSet<AcademicYear> AcademicYears { get; set; }

    public virtual DbSet<ActivitiesImage> ActivitiesImages { get; set; }


  
    public virtual DbSet<CenterRequest> CenterRequests { get; set; }



    public virtual DbSet<DailyEvaluation> DailyEvaluations { get; set; }

    public virtual DbSet<DailyMemorization> DailyMemorizations { get; set; }

    public virtual DbSet<DailyReview> DailyReviews { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<EvaluationMistake> EvaluationMistakes { get; set; }

    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamType> ExamTypes { get; set; }


    public virtual DbSet<Halaqa> Halaqas { get; set; }


    public virtual DbSet<HalaqaManhaj> HalaqaManhajs { get; set; }

    public virtual DbSet<LeaderboardCriterion> LeaderboardCriteria { get; set; }



    public virtual DbSet<Manhaj> Manhajs { get; set; }

    public virtual DbSet<MemorizationPath> MemorizationPath { get; set; }

    public virtual DbSet<MistakeType> MistakeTypes { get; set; }

    public virtual DbSet<NotificationLog> NotificationLogs { get; set; }

    public virtual DbSet<NotificationSchedule> NotificationSchedules { get; set; }


    public virtual DbSet<Parent> Parents { get; set; }

    public virtual DbSet<PathHalaqaRelationship> PathHalaqaRelationships { get; set; }

    public virtual DbSet<Person> People { get; set; }


    public virtual DbSet<Student> Students { get; set; }


    public virtual DbSet<StudentEvaluation> StudentEvaluations { get; set; }




    public virtual DbSet<Teacher> Teachers { get; set; }

    public virtual DbSet<TeacherAttendance> TeacherAttendances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AcademicYear>(entity =>
        {
            entity.ToTable("AcademicYear");

            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.AcademicYear1)
                .HasMaxLength(50)
                .HasColumnName("AcademicYear");
        });

        modelBuilder.Entity<ActivitiesImage>(entity =>
        {
            entity.HasKey(e => e.ActivityImageId);

            entity.HasIndex(e => e.ExpenseId, "IX_ActivitiesImages_ExpenseID");

            entity.Property(e => e.ActivityImageId).HasColumnName("ActivityImageID");
            entity.Property(e => e.Caption).HasMaxLength(100);
            entity.Property(e => e.ExpenseId).HasColumnName("ExpenseID");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("ImageURL");

        });

     
        modelBuilder.Entity<DailyEvaluation>(entity =>
        {
            entity.ToTable("DailyEvaluation");

            entity.HasIndex(e => e.StudentId, "IX_DailyEvaluation_StudentID");

            entity.Property(e => e.DailyEvaluationId).HasColumnName("DailyEvaluationID");
            entity.Property(e => e.AttendanceStatus).HasMaxLength(20);
            entity.Property(e => e.StudentId).HasColumnName("StudentID");

        });

        modelBuilder.Entity<DailyMemorization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_DailyMemorizePlans");

            entity.ToTable("DailyMemorization");
        });

        modelBuilder.Entity<DailyReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DailyRev__3214EC07D9BD83CA");

            entity.ToTable("DailyReview");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Surah).HasMaxLength(100);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmployeeId).HasName("PK__Employee__7AD04F112E0C1FC9");

            entity.ToTable("Employee");

            entity.Property(e => e.Education).HasMaxLength(100);
            entity.Property(e => e.Experience).HasMaxLength(100);
            entity.Property(e => e.Job).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
        });

        modelBuilder.Entity<EvaluationMistake>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Evaluati__3214EC072DC68AC4");

            entity.ToTable("EvaluationMistake");

            entity.HasIndex(e => new { e.EvaluationId, e.MistakeTypeId }, "UQ_EvalMistake").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.MistakeType).WithMany(p => p.EvaluationMistakes)
                .HasForeignKey(d => d.MistakeTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EvaluationMistake");
        });

        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Exam__3214EC078DE95576");

            entity.ToTable("Exam");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
        });

        modelBuilder.Entity<ExamType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ExamType__3214EC07DA73FC26");

            entity.ToTable("ExamType");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });


        modelBuilder.Entity<Halaqa>(entity =>
        {
            entity.ToTable("Halaqa");

            entity.HasIndex(e => e.AcademicYearId, "IX_Halaqa_AcademicYearID");

            entity.HasIndex(e => e.TeacherId, "IX_Halaqa_TeacherID");

            entity.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
            entity.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Period).HasMaxLength(50);
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.AcademicYear).WithMany(p => p.Halaqas).HasForeignKey(d => d.AcademicYearId);

            entity.HasOne(d => d.Teacher).WithMany(p => p.Halaqas).HasForeignKey(d => d.TeacherId);
        });

        modelBuilder.Entity<HalaqaManhaj>(entity =>
        {
            entity.ToTable("HalaqaManhaj");

            entity.HasIndex(e => e.HalaqaId, "IX_HalaqaManhaj_HalaqaID");

            entity.HasIndex(e => e.ManhajId, "IX_HalaqaManhaj_ManhajID");

            entity.Property(e => e.HalaqaManhajId).HasColumnName("HalaqaManhajID");
            entity.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
            entity.Property(e => e.ManhajId).HasColumnName("ManhajID");

            entity.HasOne(d => d.Halaqa).WithMany(p => p.HalaqaManhajs).HasForeignKey(d => d.HalaqaId);

            entity.HasOne(d => d.Manhaj).WithMany(p => p.HalaqaManhajs).HasForeignKey(d => d.ManhajId);
        });

        modelBuilder.Entity<LeaderboardCriterion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Leaderbo__3214EC07D3FE0728");

            entity.HasIndex(e => new { e.RoleType, e.Metric }, "UQ_Center_Role_Metric").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Metric).HasMaxLength(50);
            entity.Property(e => e.RoleType).HasMaxLength(20);
            entity.Property(e => e.Weight)
                .HasDefaultValue(1.0m)
                .HasColumnType("decimal(5, 2)");
        });

 

        modelBuilder.Entity<Manhaj>(entity =>
        {
            entity.ToTable("Manhaj");

            entity.Property(e => e.ManhajId).HasColumnName("ManhajID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Picture)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MemorizationPath>(entity =>
        {
            entity.HasKey(e => e.PathId);

            entity.ToTable("MemorizationPath");

            entity.Property(e => e.PathId).HasColumnName("PathID");
            entity.Property(e => e.MemorizeFrom).HasMaxLength(50);
            entity.Property(e => e.MemorizeTo).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<MistakeType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MistakeT__3214EC07AFBE361D");

            entity.ToTable("MistakeType");

            entity.HasIndex(e => e.Name, "UQ__MistakeT__737584F657A52FEA").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<NotificationLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC07CCCFBA11");

            entity.ToTable("NotificationLog");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Channel)
                .HasMaxLength(50)
                .HasDefaultValue("WhatsApp");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysutcdatetime())")
                .HasColumnType("datetime");
            entity.Property(e => e.DeliveryStatus).HasMaxLength(50);
            entity.Property(e => e.ErrorMessage).HasMaxLength(1000);
            entity.Property(e => e.SentAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<NotificationSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Notifica__3214EC07B4B02B7A");

            entity.ToTable("NotificationSchedule");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

   

        modelBuilder.Entity<PathHalaqaRelationship>(entity =>
        {
            entity.HasKey(e => e.PathHalaqaId);

            entity.ToTable("Path_Halaqa_Relationship");

            entity.HasIndex(e => e.HalaqaId, "IX_Path_Halaqa_Relationship_HalaqaID");

            entity.HasIndex(e => e.MemorizationPathPathId, "IX_Path_Halaqa_Relationship_MemorizationPathPathId");

            entity.Property(e => e.PathHalaqaId).HasColumnName("PathHalaqaID");
            entity.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
            entity.Property(e => e.PathId).HasColumnName("PathID");

            entity.HasOne(d => d.Halaqa).WithMany(p => p.PathHalaqaRelationships).HasForeignKey(d => d.HalaqaId);

            entity.HasOne(d => d.MemorizationPath).WithMany(p => p.PathHalaqaRelationships).HasForeignKey(d => d.MemorizationPathPathId);
        });

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK__Person__AA2FFBE53193C89D");

            entity.ToTable("Person");

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
        });



        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.HasIndex(e => e.HalaqaId, "IX_Student_HalaqaID");

            entity.HasIndex(e => e.ParentId, "IX_Student_ParentID");

            entity.Property(e => e.StudentId).HasColumnName("StudentID");
            entity.Property(e => e.BeginOfMemorize).HasMaxLength(50);
            entity.Property(e => e.CurrentEducationalLevel).HasMaxLength(100);
            entity.Property(e => e.EducationalQualification).HasMaxLength(100);
            entity.Property(e => e.HalaqaId).HasColumnName("HalaqaID");
            entity.Property(e => e.MemorizationQuorum).HasMaxLength(50);
            entity.Property(e => e.ParentId).HasColumnName("ParentID");

            entity.HasOne(d => d.Halaqa).WithMany(p => p.Students)
                .HasForeignKey(d => d.HalaqaId)
                .HasConstraintName("FK__Student__HalaqaI__73BA3083");

            entity.HasOne(d => d.Parent).WithMany(p => p.Students)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK__Student__ParentI__74AE54BC");

            entity.HasOne(d => d.Person).WithMany(p => p.Students)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_Student_Person");
        });


        modelBuilder.Entity<StudentEvaluation>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__StudentE__3214EC07A58A2D27");

            entity.ToTable("StudentEvaluation");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentEvaluations)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Student_Evalution");
        });




        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teacher");

            entity.HasIndex(e => e.UserId, "IX_Teacher_UserId");

            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");
            entity.Property(e => e.AmountOfMemorization).HasMaxLength(20);
            entity.Property(e => e.Courses).HasMaxLength(100);
            entity.Property(e => e.Idnumber).HasMaxLength(11);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);

            entity.HasOne(d => d.Employee).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Teacher_Employee");

            entity.HasOne(d => d.Person).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.PersonId)
                .HasConstraintName("FK_Teacher_Person");

            entity.HasOne(d => d.User).WithMany(p => p.Teachers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Teacher_AspNetUsers");
        });

        modelBuilder.Entity<TeacherAttendance>(entity =>
        {
            entity.ToTable("TeacherAttendance");

            entity.HasIndex(e => e.RecordedByNavigationId, "IX_TeacherAttendance_RecordedByNavigationId");

            entity.HasIndex(e => e.TeacherId, "IX_TeacherAttendance_TeacherID");

            entity.Property(e => e.TeacherAttendanceId).HasColumnName("TeacherAttendanceID");
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.TeacherId).HasColumnName("TeacherID");

            entity.HasOne(d => d.RecordedByNavigation).WithMany(p => p.TeacherAttendances).HasForeignKey(d => d.RecordedByNavigationId);

            entity.HasOne(d => d.Teacher).WithMany(p => p.TeacherAttendances).HasForeignKey(d => d.TeacherId);
        });

    }

}
