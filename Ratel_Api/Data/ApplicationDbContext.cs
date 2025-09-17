using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Ratel_Api.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Ratel_Api.Data.Configurations;

namespace Ratel_Api.Data
{
    public partial class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }








      

        public virtual DbSet<AcademicYear> AcademicYears { get; set; } = null!;
        public virtual DbSet<ActivitiesImage> ActivitiesImages { get; set; } = null!;
        public virtual DbSet<AnnualReport> AnnualReports { get; set; } = null!;
        public virtual DbSet<CenterAnnualReport> CenterAnnualReports { get; set; } = null!;
        public virtual DbSet<DailyEvaluation> DailyEvaluations { get; set; } = null!;
        public virtual DbSet<Expense> Expenses { get; set; } = null!;
        public virtual DbSet<FinalExam> FinalExams { get; set; } = null!;
        public virtual DbSet<FinancialSummary> FinancialSummaries { get; set; } = null!;
        public virtual DbSet<FinancialSupport> FinancialSupports { get; set; } = null!;
        public virtual DbSet<Halaqa> Halaqas { get; set; } = null!;
        public virtual DbSet<HalaqaManhaj> HalaqaManhajs { get; set; } = null!;
        public virtual DbSet<Manhaj> Manhajs { get; set; } = null!;
        public virtual DbSet<MonthlyExam> MonthlyExams { get; set; } = null!;
        public virtual DbSet<Parent> Parents { get; set; } = null!;
        public virtual DbSet<MemorizationPath> MemorizationPath { get; set; } = null!;
        public virtual DbSet<PathHalaqaRelationship> PathHalaqaRelationships { get; set; } = null!;
        public virtual DbSet<Student> Students { get; set; } = null!;
        public virtual DbSet<Teacher> Teachers { get; set; } = null!;
        public virtual DbSet<TeacherAttendance> TeacherAttendances { get; set; } = null!;
        public virtual DbSet<TermReport> TermReports { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }

   
}
