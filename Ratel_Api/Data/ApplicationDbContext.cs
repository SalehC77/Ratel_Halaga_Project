using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Ratel_Api.Entities;


namespace Ratel_Api.Data;

public class ApplicationDbContext
    : IdentityDbContext<AppUser, ApplicationRole, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(warnings =>
            warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
    }
    public virtual DbSet<AcademicYear> AcademicYears { get; set; }



   public virtual DbSet<DailyMemorization> DailyMemorizations { get; set; }
    public virtual DbSet<DailyMemorizationMistake> DailyMemorizationMistakes { get; set; }

    public virtual DbSet<CenterRequest> CenterRequests { get; set; }

    public DbSet<CenterMarks> Centers { get; set; }

    public virtual DbSet<DailyReviewMistake> DailyReviewMistakes { get; set; }
    public virtual DbSet<Appreciation> Appreciations { get; set; }
    public virtual DbSet<AppreciationAndGrade> AppreciationAndGrades { get; set; }
    public virtual DbSet<ExamMistake> ExamMistakes { get; set; }
    public virtual DbSet<Student> Students { get; set; }
    public virtual DbSet<StudentAttendance> StudentAttendances { get; set; }

    public DbSet<DailyReview> DailyReviews { get; set; }


    public virtual DbSet<Exam> Exams { get; set; }

    public virtual DbSet<ExamType> ExamTypes { get; set; }


    public virtual DbSet<Halaqa> Halaqas { get; set; }


    public virtual DbSet<HalaqaManhaj> HalaqaManhajs { get; set; }




    public virtual DbSet<Manhaj> Manhajs { get; set; }

    public virtual DbSet<MemorizationPath> MemorizationPath { get; set; }

    public virtual DbSet<MistakeType> MistakeTypes { get; set; }

    public virtual DbSet<NotificationLog> NotificationLogs { get; set; }

    public virtual DbSet<NotificationSchedule> NotificationSchedules { get; set; }


    public virtual DbSet<Parent> Parents { get; set; }

    public virtual DbSet<PathHalaqaRelationship> PathHalaqaRelationships { get; set; }

    public virtual DbSet<Person> People { get; set; }

    public virtual DbSet<CenterMarks> CenterMarks { get; set; }
    public virtual DbSet<ActivityImage> ActivityImages { get; set; }



    public virtual DbSet<Activity> Activities { get; set; }


    public virtual DbSet<Teacher> Teachers { get; set; }
    public virtual DbSet<MemorizationExam> MemorizationExams { get; set; } = null!;


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<IdentityUserRole<int>>().HasData(
         new IdentityUserRole<int>
         {
             UserId = 1, 
             RoleId = 1  
         },
         new IdentityUserRole<int>
         {
             UserId = 2,
             RoleId = 2
         }
     );

        modelBuilder.Entity<MemorizationExam>()
            .HasOne(m => m.Exam)
            .WithOne(e => e.MemorizationExam)
            .HasForeignKey<MemorizationExam>(m => m.ExamId);

        modelBuilder.Entity<StudentAttendance>()
            .HasOne(sa => sa.halaqa)
            .WithMany(h => h.StudentAttendances)
            .HasForeignKey(sa => sa.HalaqaId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<AcademicYear>(entity =>
        {
            entity.ToTable("AcademicYear");


        });



        modelBuilder.Entity<ActivityImage>(entity =>
    {
        entity.HasKey(e => e.Id);


        entity.Property(e => e.ImageUrl)
            .HasMaxLength(255)
            .IsUnicode(false);

    });



        modelBuilder.Entity<DailyReview>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DailyRev__3214EC07D9BD83CA");

            entity.ToTable("DailyReview");

            entity.Property(e => e.Id).ValueGeneratedNever();

        });



        modelBuilder.Entity<Exam>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Exam__3214EC078DE95576");

            entity.ToTable("Exam");

            entity.HasOne(e => e.Manhaj)
                  .WithMany(m => m.exams)
                  .HasForeignKey(e => e.ManhajId)
                  .OnDelete(DeleteBehavior.Restrict);


        });

        modelBuilder.Entity<ExamType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ExamType__3214EC07DA73FC26");

            entity.ToTable("ExamType");
            entity.Property(e => e.Name).HasMaxLength(100);
        });



        modelBuilder.Entity<HalaqaManhaj>(entity =>
        {
            entity.ToTable("HalaqaManhaj");

            entity.HasIndex(e => e.HalaqaId, "IX_HalaqaManhaj_HalaqaId");

            entity.HasIndex(e => e.ManahjId, "IX_HalaqaManhaj_ManhajId");

            entity.HasOne(d => d.Halaqa).WithMany(p => p.HalaqaManhajs).HasForeignKey(d => d.HalaqaId);

            entity.HasOne(d => d.Manhaj).WithMany(p => p.HalaqaManhajs).HasForeignKey(d => d.ManahjId);
        });



        modelBuilder.Entity<Manhaj>(entity =>
        {
            entity.ToTable("Manhaj");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Picture)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MemorizationPath>(entity =>
        {


            entity.ToTable("MemorizationPath");

            entity.Property(e => e.MemorizeFrom).HasMaxLength(50);
            entity.Property(e => e.MemorizeTo).HasMaxLength(50);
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

            entity.ToTable("Path_Halaqa_Relationship");

            entity.HasIndex(e => e.HalaqaId, "IX_Path_Halaqa_Relationship_HalaqaID");

            entity.HasIndex(e => e.MemorizationPathPathId, "IX_Path_Halaqa_Relationship_MemorizationPathPathId");



            entity.HasOne(d => d.Halaqa).WithMany(p => p.PathHalaqaRelationships).HasForeignKey(d => d.HalaqaId);

            entity.HasOne(d => d.MemorizationPath).WithMany(p => p.PathHalaqaRelationships).HasForeignKey(d => d.MemorizationPathPathId);
        });



        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("Student");

            entity.HasIndex(e => e.HalaqaId, "IX_Student_HalaqaId");

            entity.HasIndex(e => e.ParentId, "IX_Student_ParentId");



            entity.HasOne(d => d.Halaqa).WithMany(p => p.Students)
                .HasForeignKey(d => d.HalaqaId)
                .HasConstraintName("FK__Student__HalaqaI__73BA3083");
            




        });






        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("Teacher");

            entity.HasIndex(e => e.UserId, "IX_Teacher_UserId");


            entity.Property(e => e.AmountOfMemorization).HasMaxLength(20);







        });

        
    }

}
