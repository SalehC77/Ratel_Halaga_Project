using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AcademicYear",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateOfBeginYear = table.Column<DateOnly>(type: "date", nullable: false),
                    DateOfEndYear = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StudentRegistrationSuspensionDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYear", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Activities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appreciation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppreciationName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appreciation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CenterMarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyMemorizationMarks = table.Column<int>(type: "int", nullable: false),
                    DailyReviewMarks = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CenterMarks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CenterRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CenterName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    BrandColors = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Overview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CenterRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ExamType__3214EC07DA73FC26", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemorizationPath",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemorizeFrom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MemorizeTo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorizationPath", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MistakeType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PenaltyPerMistake = table.Column<decimal>(type: "decimal(5,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MistakeType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificationLog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ProgressSummaryId = table.Column<int>(type: "int", nullable: true),
                    Channel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "WhatsApp"),
                    MessageBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    DeliveryStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Notifica__3214EC07CCCFBA11", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NotificationSchedule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<byte>(type: "tinyint", nullable: false),
                    TimeOfDay = table.Column<TimeOnly>(type: "time", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Notifica__3214EC07B4B02B7A", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WhatsUpNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivityImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivityImages_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AppreciationAndGrades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppreciationId = table.Column<int>(type: "int", nullable: false),
                    MinimumScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppreciationAndGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppreciationAndGrades_Appreciation_AppreciationId",
                        column: x => x.AppreciationId,
                        principalTable: "Appreciation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teacher",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AmountOfMemorization = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PersonID = table.Column<int>(type: "int", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Education = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Experience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Courses = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MaritalStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MemorizationLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PassportNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsMojaz = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teacher", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teacher_People_PersonID",
                        column: x => x.PersonID,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<int>(type: "int", nullable: true),
                    EmailConfirmationCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EmailConfirmationCodeExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Teacher_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teacher",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Halaqa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TeacherId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halaqa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Halaqa_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Halaqa_Teacher_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teacher",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Path_Halaqa_Relationship",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PathId = table.Column<int>(type: "int", nullable: false),
                    HalaqaId = table.Column<int>(type: "int", nullable: false),
                    MemorizationPathPathId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Path_Halaqa_Relationship", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Path_Halaqa_Relationship_Halaqa_HalaqaId",
                        column: x => x.HalaqaId,
                        principalTable: "Halaqa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Path_Halaqa_Relationship_MemorizationPath_MemorizationPathPathId",
                        column: x => x.MemorizationPathPathId,
                        principalTable: "MemorizationPath",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentEducationalLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EducationalQualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HalaqaID = table.Column<int>(type: "int", nullable: false),
                    ParentID = table.Column<int>(type: "int", nullable: false),
                    BeginOfMemorize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CurrentMemorizedJuz = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Id);
           
                    table.ForeignKey(
                        name: "FK_Student_People_PersonId",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Student__HalaqaI__73BA3083",
                        column: x => x.HalaqaID,
                        principalTable: "Halaqa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyMemorizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FromSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromNumber = table.Column<int>(type: "int", nullable: false),
                    ToNumber = table.Column<int>(type: "int", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AppreciationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMemorizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyMemorizations_Appreciation_AppreciationId",
                        column: x => x.AppreciationId,
                        principalTable: "Appreciation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyMemorizations_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    FromSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromNumber = table.Column<int>(type: "int", nullable: false),
                    ToNumber = table.Column<int>(type: "int", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AppreciationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyReviews_Appreciation_AppreciationId",
                        column: x => x.AppreciationId,
                        principalTable: "Appreciation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DailyReviews_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Manhaj",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Picture = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfLessons = table.Column<int>(type: "int", nullable: false),
                    PdfFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetAudionce = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manhaj", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Manhaj_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    HalaqaId = table.Column<int>(type: "int", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    AttendanceStatus = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAttendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentAttendance_Halaqa_HalaqaId",
                        column: x => x.HalaqaId,
                        principalTable: "Halaqa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAttendance_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyMemorizationMistakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyMemorizationId = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMemorizationMistakes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyMemorizationMistakes_DailyMemorizations_DailyMemorizationId",
                        column: x => x.DailyMemorizationId,
                        principalTable: "DailyMemorizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyMemorizationMistakes_MistakeType_MistakeTypeId",
                        column: x => x.MistakeTypeId,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyReviewMistakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyReviewId = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyReviewMistakes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyReviewMistakes_DailyReviews_DailyReviewId",
                        column: x => x.DailyReviewId,
                        principalTable: "DailyReviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyReviewMistakes_MistakeType_MistakeTypeId",
                        column: x => x.MistakeTypeId,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Exam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamDegree = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HalaqaId = table.Column<int>(type: "int", nullable: false),
                    ManhajId = table.Column<int>(type: "int", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExamTypeId = table.Column<int>(type: "int", nullable: false),
                    ExamCategory = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Exam__3214EC078DE95576", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exam_ExamType_ExamTypeId",
                        column: x => x.ExamTypeId,
                        principalTable: "ExamType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Exam_Halaqa_HalaqaId",
                        column: x => x.HalaqaId,
                        principalTable: "Halaqa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Exam_Manhaj_ManhajId",
                        column: x => x.ManhajId,
                        principalTable: "Manhaj",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exam_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HalaqaManhaj",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HalaqaId = table.Column<int>(type: "int", nullable: false),
                    ManahjId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HalaqaManhaj", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HalaqaManhaj_Halaqa_HalaqaId",
                        column: x => x.HalaqaId,
                        principalTable: "Halaqa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HalaqaManhaj_Manhaj_ManahjId",
                        column: x => x.ManahjId,
                        principalTable: "Manhaj",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemorizationExams",
                columns: table => new
                {
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false),
                    FromSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromNumber = table.Column<int>(type: "int", nullable: false),
                    ToNumber = table.Column<int>(type: "int", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorizationExams", x => x.ExamId);
                    table.ForeignKey(
                        name: "FK_MemorizationExams_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentExam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ExamCategory = table.Column<int>(type: "int", nullable: false),
                    Degree = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AppreciationId = table.Column<int>(type: "int", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentExam", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentExam_Appreciation_AppreciationId",
                        column: x => x.AppreciationId,
                        principalTable: "Appreciation",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentExam_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
        
                });

            migrationBuilder.CreateTable(
                name: "StudentMemorizationExams",
                columns: table => new
                {
                    StudentExamId = table.Column<int>(type: "int", nullable: false),
                    FromSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ToSurah = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FromNumber = table.Column<int>(type: "int", nullable: false),
                    ToNumber = table.Column<int>(type: "int", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPenalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentMemorizationExams", x => x.StudentExamId);
                    table.ForeignKey(
                        name: "FK_StudentMemorizationExams_StudentExam_StudentExamId",
                        column: x => x.StudentExamId,
                        principalTable: "StudentExam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentExamMistakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentMemorizationExamId = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    MemorizationExamExamId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentExamMistakes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentExamMistakes_MemorizationExams_MemorizationExamExamId",
                        column: x => x.MemorizationExamExamId,
                        principalTable: "MemorizationExams",
                        principalColumn: "ExamId");
                    table.ForeignKey(
                        name: "FK_StudentExamMistakes_MistakeType_MistakeTypeId",
                        column: x => x.MistakeTypeId,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentExamMistakes_StudentMemorizationExams_StudentMemorizationExamId",
                        column: x => x.StudentMemorizationExamId,
                        principalTable: "StudentMemorizationExams",
                        principalColumn: "StudentExamId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AcademicYear",
                columns: new[] { "ID", "DateOfBeginYear", "DateOfEndYear", "IsActive", "StudentRegistrationSuspensionDate" },
                values: new object[,]
                {
                    { 1, new DateOnly(2019, 9, 1), new DateOnly(2020, 6, 30), false, new DateOnly(2019, 12, 15) },
                    { 2, new DateOnly(2020, 9, 1), new DateOnly(2021, 6, 30), false, new DateOnly(2020, 12, 15) },
                    { 3, new DateOnly(2021, 9, 1), new DateOnly(2022, 6, 30), false, new DateOnly(2021, 12, 15) },
                    { 4, new DateOnly(2022, 9, 1), new DateOnly(2023, 6, 30), false, new DateOnly(2022, 12, 15) },
                    { 5, new DateOnly(2023, 9, 1), new DateOnly(2024, 6, 30), true, new DateOnly(2023, 12, 15) },
                    { 6, new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30), false, new DateOnly(2024, 12, 15) },
                    { 7, new DateOnly(2025, 9, 1), new DateOnly(2026, 6, 30), false, new DateOnly(2025, 12, 15) },
                    { 8, new DateOnly(2026, 9, 1), new DateOnly(2027, 6, 30), false, new DateOnly(2026, 12, 15) },
                    { 9, new DateOnly(2027, 9, 1), new DateOnly(2028, 6, 30), false, new DateOnly(2027, 12, 15) },
                    { 10, new DateOnly(2028, 9, 1), new DateOnly(2029, 6, 30), false, new DateOnly(2028, 12, 15) },
                    { 11, new DateOnly(2029, 9, 1), new DateOnly(2030, 6, 30), false, new DateOnly(2029, 12, 15) },
                    { 12, new DateOnly(2030, 9, 1), new DateOnly(2031, 6, 30), false, new DateOnly(2030, 12, 15) },
                    { 13, new DateOnly(2031, 9, 1), new DateOnly(2032, 6, 30), false, new DateOnly(2031, 12, 15) },
                    { 14, new DateOnly(2032, 9, 1), new DateOnly(2033, 6, 30), false, new DateOnly(2032, 12, 15) },
                    { 15, new DateOnly(2033, 9, 1), new DateOnly(2034, 6, 30), false, new DateOnly(2033, 12, 15) },
                    { 16, new DateOnly(2034, 9, 1), new DateOnly(2035, 6, 30), false, new DateOnly(2034, 12, 15) },
                    { 17, new DateOnly(2035, 9, 1), new DateOnly(2036, 6, 30), false, new DateOnly(2035, 12, 15) },
                    { 18, new DateOnly(2036, 9, 1), new DateOnly(2037, 6, 30), false, new DateOnly(2036, 12, 15) },
                    { 19, new DateOnly(2037, 9, 1), new DateOnly(2038, 6, 30), false, new DateOnly(2037, 12, 15) },
                    { 20, new DateOnly(2038, 9, 1), new DateOnly(2039, 6, 30), false, new DateOnly(2038, 12, 15) }
                });

            migrationBuilder.InsertData(
                table: "Activities",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "مسابقة لحفظ وتلاوة القرآن الكريم", "مسابقة القرآن" },
                    { 2, "رحلة علمية وثقافية", "رحلة طلابية" },
                    { 3, "تكريم الطلاب المتميزين", "حفل ختامي" },
                    { 4, "تدريب على مهارات الخطابة", "ورشة تعليم" },
                    { 5, "أنشطة متنوعة للطلاب", "يوم مفتوح" },
                    { 6, "أنشطة خلال الإجازة الصيفية", "برنامج صيفي" },
                    { 7, "نصائح حول الحفظ والمراجعة", "محاضرة توجيهية" },
                    { 8, "مشاركة في خدمة المجتمع", "حملة تطوعية" },
                    { 9, "عرض مشاريع وأعمال الطلاب", "معرض علمي" },
                    { 10, "تحسين التلاوة ومخارج الحروف", "دورة تجويد" }
                });

            migrationBuilder.InsertData(
                table: "Appreciation",
                columns: new[] { "Id", "AppreciationName" },
                values: new object[,]
                {
                    { 1, " ممتاز" },
                    { 2, "جيد جدا" },
                    { 3, "جيد" },
                    { 4, "مقبول" },
                    { 5, "ضعيف" }
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "1", "أداري", "أداري" },
                    { 2, "2", "معلم", "معلم" }
                });

            migrationBuilder.InsertData(
                table: "CenterMarks",
                columns: new[] { "Id", "DailyMemorizationMarks", "DailyReviewMarks" },
                values: new object[] { 1, 20, 15 });

            migrationBuilder.InsertData(
                table: "ExamType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "شهري" },
                    { 2, "نهائي" }
                });

            migrationBuilder.InsertData(
                table: "Manhaj",
                columns: new[] { "Id", "AuthorName", "Goals", "Name", "NumberOfLessons", "PdfFilePath", "Picture", "StudentId", "TargetAudionce" },
                values: new object[,]
                {
                    { 1, "محمد نور", "تعليم قراءة القرآن", "القاعدة النورانية", 20, null, "/images/manahj/1.jpg", null, "مبتدئين" },
                    { 2, "أحمد خليل", "إتقان أحكام التجويد", "التجويد الميسر", 25, null, "/images/manahj/2.jpg", null, "متقدمين" },
                    { 3, "سعيد العمري", "حفظ جزء عم مع التفسير", "حفظ جزء عم", 15, null, "/images/manahj/3.jpg", null, "أطفال" },
                    { 4, "عبدالرحمن السعدي", "توسيع الفهم القرآني", "دروس التفسير", 30, null, "/images/manahj/4.jpg", null, "معلمين" },
                    { 5, "سالم الحربي", "تنظيم عملية الحفظ", "أساسيات الحفظ", 18, null, "/images/manahj/5.jpg", null, "جميع الفئات" },
                    { 6, "خالد العتيبي", "إتقان التلاوة الصحيحة", "منهج التلاوة الصحيحة", 22, null, "/images/manahj/6.jpg", null, "مبتدئين" },
                    { 7, "محمد البراهيم", "حفظ جزء تبارك بسهولة", "حفظ جزء تبارك", 12, null, "/images/manahj/7.jpg", null, "أطفال" },
                    { 8, "عبدالله السلمي", "إتقان قواعد التجويد", "منهج التجويد الكامل", 35, null, "/images/manahj/8.jpg", null, "متقدمين" },
                    { 9, "سلمان القحطاني", "تقسيم الجزء إلى دروس سهلة", "حفظ جزء الربع", 14, null, "/images/manahj/9.jpg", null, "أطفال" },
                    { 10, "أحمد الشمري", "تقنيات الحفظ الفعّال", "التحفيظ العملي", 28, null, "/images/manahj/10.jpg", null, "جميع الفئات" },
                    { 11, "محمد الزهراني", "حفظ القرآن خطوة خطوة", "منهج الحفظ المتدرج", 20, null, "/images/manahj/11.jpg", null, "مبتدئين" },
                    { 12, "سعيد العسيري", "تعليم التجويد للأطفال", "تجويد الأطفال", 15, null, "/images/manahj/12.jpg", null, "أطفال" },
                    { 13, "خالد الحمادي", "تقسيم الحفظ بطريقة ممتعة", "حفظ جزء تبارك للأطفال", 10, null, "/images/manahj/13.jpg", null, "أطفال" },
                    { 14, "عبدالرحمن المطيري", "فهم القرآن بسهولة", "التفسير المبسط", 25, null, "/images/manahj/14.jpg", null, "جميع الفئات" },
                    { 15, "سلمان العتيبي", "تحفيظ جزء عم بطريقة مبسطة", "حفظ جزء عم للأطفال", 12, null, "/images/manahj/15.jpg", null, "أطفال" },
                    { 16, "أحمد البلوشي", "تصحيح القراءة وتحسينها", "منهج القراءة الصحيحة", 20, null, "/images/manahj/16.jpg", null, "مبتدئين" },
                    { 17, "خالد الغامدي", "إتقان أحكام التجويد للشباب", "تجويد الشباب", 30, null, "/images/manahj/17.jpg", null, "متقدمين" },
                    { 18, "سعيد القرشي", "حفظ أجزاء قصيرة بسهولة", "حفظ جزء الربع للأطفال", 14, null, "/images/manahj/18.jpg", null, "أطفال" },
                    { 19, "محمد السالمي", "حفظ القرآن بطريقة ممتعة", "التحفيظ المرح", 18, null, "/images/manahj/19.jpg", null, "أطفال" },
                    { 20, "عبدالله الفيفي", "تقوية الحفظ للطلاب الكبار", "منهج الحفظ المتقدم", 35, null, "/images/manahj/20.jpg", null, "متقدمين" },
                    { 21, "سالم العتيبي", "حفظ جزء عم للمبتدئين", "حفظ جزء عم للمبتدئين", 12, null, "/images/manahj/21.jpg", null, "أطفال" },
                    { 22, "أحمد الغامدي", "فهم الآيات بطريقة سهلة", "التفسير للأطفال", 20, null, "/images/manahj/22.jpg", null, "أطفال" },
                    { 23, "محمد العمري", "تعليم التجويد بطريقة ممتعة", "التجويد للأطفال", 15, null, "/images/manahj/23.jpg", null, "أطفال" },
                    { 24, "خالد الزهراني", "تقنيات الحفظ السريع", "منهج الحفظ السريع", 25, null, "/images/manahj/24.jpg", null, "متقدمين" },
                    { 25, "سعيد الحربي", "تنظيم حفظ يومي فعال", "دروس الحفظ اليومية", 20, null, "/images/manahj/25.jpg", null, "جميع الفئات" },
                    { 26, "عبدالله العسيري", "تحسين القراءة للأطفال", "منهج التجويد للأطفال", 30, null, "/images/manahj/26.jpg", null, "أطفال" },
                    { 27, "أحمد السالمي", "تقسيم الحفظ بطريقة سهلة", "حفظ جزء تبارك للمبتدئين", 12, null, "/images/manahj/27.jpg", null, "أطفال" },
                    { 28, "سلمان القحطاني", "فهم معاني القرآن بسهولة", "التفسير المبسط للشباب", 28, null, "/images/manahj/28.jpg", null, "شباب" },
                    { 29, "محمد الحمادي", "تحسين مخارج الحروف", "منهج القراءة المتقنة", 22, null, "/images/manahj/29.jpg", null, "مبتدئين" },
                    { 30, "سعيد البلوشي", "تعليم الحفظ بطريقة ممتعة", "الحفظ المرح للأطفال", 18, null, "/images/manahj/30.jpg", null, "أطفال" },
                    { 31, "خالد العتيبي", "إتقان أحكام التجويد", "منهج التجويد المتقدم", 35, null, "/images/manahj/31.jpg", null, "متقدمين" },
                    { 32, "أحمد الزهراني", "تقسيم الجزء لسهولة الحفظ", "حفظ جزء الربع المتدرج", 14, null, "/images/manahj/32.jpg", null, "أطفال" },
                    { 33, "سعيد الحربي", "تنظيم الحفظ يومياً", "منهج الحفظ اليومي", 20, null, "/images/manahj/33.jpg", null, "جميع الفئات" },
                    { 34, "عبدالله القحطاني", "فهم الآيات بسهولة", "التفسير السهل للأطفال", 25, null, "/images/manahj/34.jpg", null, "أطفال" },
                    { 35, "محمد السالمي", "حفظ جزء عم بسرعة", "حفظ جزء عم السريع", 12, null, "/images/manahj/35.jpg", null, "أطفال" },
                    { 36, "خالد العمري", "تجويد الأطفال بشكل متقن", "منهج التجويد للأطفال المتقدمين", 30, null, "/images/manahj/36.jpg", null, "متقدمين" },
                    { 37, "أحمد البلوشي", "تقسيم الحفظ اليومي", "حفظ جزء تبارك اليومي", 12, null, "/images/manahj/37.jpg", null, "أطفال" },
                    { 38, "سعيد القرشي", "تقنيات الحفظ للشباب", "التحفيظ العملي للشباب", 28, null, "/images/manahj/38.jpg", null, "شباب" },
                    { 39, "محمد الغامدي", "حفظ القرآن بطريقة تفاعلية", "منهج الحفظ التفاعلي", 20, null, "/images/manahj/39.jpg", null, "جميع الفئات" },
                    { 40, "خالد السلمي", "تعليم الأطفال الصغار حفظ جزء عم", "حفظ جزء عم للأطفال الصغار", 10, null, "/images/manahj/40.jpg", null, "أطفال" },
                    { 41, "سالم القحطاني", "تفسير الآيات بطريقة سهلة للصغار", "التفسير المبسط للصغار", 25, null, "/images/manahj/41.jpg", null, "أطفال" },
                    { 42, "أحمد العمري", "تقسيم الحفظ بطريقة مبسطة للصغار", "حفظ جزء تبارك للصغار", 12, null, "/images/manahj/42.jpg", null, "أطفال" },
                    { 43, "سعيد الزهراني", "إتقان التجويد عملياً", "التجويد العملي", 30, null, "/images/manahj/43.jpg", null, "متقدمين" },
                    { 44, "محمد البلوشي", "تقسيم الجزء لتسهيل الحفظ", "حفظ جزء الربع للصغار", 14, null, "/images/manahj/44.jpg", null, "أطفال" },
                    { 45, "خالد العتيبي", "الحفظ بطريقة ممتعة", "منهج الحفظ المرح", 18, null, "/images/manahj/45.jpg", null, "أطفال" },
                    { 46, "سعيد القرشي", "تحسين القراءة للصغار", "منهج القراءة الصحيحة للصغار", 20, null, "/images/manahj/46.jpg", null, "أطفال" },
                    { 47, "محمد السالمي", "تقسيم الحفظ تدريجياً", "حفظ جزء عم المتدرج", 12, null, "/images/manahj/47.jpg", null, "أطفال" },
                    { 48, "خالد العمري", "إتقان أحكام التجويد", "منهج التجويد المتقن", 35, null, "/images/manahj/48.jpg", null, "متقدمين" },
                    { 49, "أحمد البلوشي", "الحفظ اليومي بطريقة ممتعة", "الحفظ اليومي التفاعلي", 20, null, "/images/manahj/49.jpg", null, "جميع الفئات" },
                    { 50, "سعيد الحربي", "تحفيظ القرآن كاملاً", "منهج الحفظ النهائي", 35, null, "/images/manahj/50.jpg", null, "متقدمين" }
                });

            migrationBuilder.InsertData(
                table: "MemorizationPath",
                columns: new[] { "Id", "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[,]
                {
                    { 1, "الناس", "الذاريات", "المستوى الأول" },
                    { 2, "ق", "الشعراء", "المستوى الثاني" },
                    { 3, "الفرقان", "الرعد", "المستوى الثالث" },
                    { 4, "يوسف", "الأنعام", "المستوى الرابع" },
                    { 5, "المائدة", "الفاتحة", "المستوى الخامس" }
                });

            migrationBuilder.InsertData(
                table: "MistakeType",
                columns: new[] { "Id", "Name", "PenaltyPerMistake" },
                values: new object[,]
                {
                    { 1, "خطأ في النطق", 1.0m },
                    { 2, "كلمة ناقصة", 2.0m },
                    { 3, "كلمة زائدة", 1.5m },
                    { 4, "تجاوز آية", 3.0m },
                    { 5, "خطأ في أحكام التجويد", 1.0m },
                    { 6, "نقص في الحفظ", 2.5m },
                    { 7, "ضعف في الاسترجاع", 1.5m },
                    { 8, "خطأ في المعنى", 2.0m },
                    { 9, "بطء في التلاوة", 0.5m },
                    { 10, "قلة التركيز", 1.0m }
                });

            migrationBuilder.InsertData(
                table: "Parents",
                columns: new[] { "Id", "Name", "PhoneNumber", "WhatsUpNumber" },
                values: new object[,]
                {
                    { 1, "أحمد علي محمد", "310111", "0531123456" },
                    { 2, "محمد عمر عبدالله", "310222", "0531135801" },
                    { 3, "يوسف خالد يوسف", "310333", "0531148146" },
                    { 4, "عبدالله سعيد إبراهيم", "310444", "0531160491" },
                    { 5, "عمر حسن إسماعيل", "310555", "0531172836" },
                    { 6, "علي حسين أحمد", "310666", "0531185181" },
                    { 7, "خالد محمود محمد", "310777", "0531197526" },
                    { 8, "سعيد سامي عمر", "310888", "0531209871" },
                    { 9, "إبراهيم أنور عبدالله", "310999", "0531222216" },
                    { 10, "إسماعيل ياسر يوسف", "311110", "0531234561" },
                    { 11, "أبو ليلى خالد إبراهيم", "311221", "0531246906" },
                    { 12, "أبو نور سعيد إسماعيل", "311332", "0531259251" },
                    { 13, "أبو هدى حسن أحمد", "311443", "0531271596" },
                    { 14, "أبو منى حسين محمد", "311554", "0531283941" },
                    { 15, "أبو سارة محمود عمر", "311665", "0531296286" },
                    { 16, "أبو ريم سامي عبدالله", "311776", "0531308631" },
                    { 17, "أبو آية أنور يوسف", "311887", "0531320976" },
                    { 18, "أبو فاطمة ياسر إبراهيم", "311998", "0531333321" },
                    { 19, "أبو زينب كريم إسماعيل", "312109", "0531345666" },
                    { 20, "أبو مريم نبيل أحمد", "312220", "0531358011" },
                    { 21, "أحمد علي محمد", "312331", "0531370356" },
                    { 22, "محمد عمر عبدالله", "312442", "0531382701" },
                    { 23, "يوسف خالد يوسف", "312553", "0531395046" },
                    { 24, "عبدالله سعيد إبراهيم", "312664", "0531407391" },
                    { 25, "عمر حسن إسماعيل", "312775", "0531419736" },
                    { 26, "علي حسين أحمد", "312886", "0531432081" },
                    { 27, "خالد محمود محمد", "312997", "0531444426" },
                    { 28, "سعيد سامي عمر", "313108", "0531456771" },
                    { 29, "إبراهيم أنور عبدالله", "313219", "0531469116" },
                    { 30, "إسماعيل ياسر يوسف", "313330", "0531481461" },
                    { 31, "أبو ليلى خالد إبراهيم", "313441", "0531493806" },
                    { 32, "أبو نور سعيد إسماعيل", "313552", "0531506151" },
                    { 33, "أبو هدى حسن أحمد", "313663", "0531518496" },
                    { 34, "أبو منى حسين محمد", "313774", "0531530841" },
                    { 35, "أبو سارة محمود عمر", "313885", "0531543186" },
                    { 36, "أبو ريم سامي عبدالله", "313996", "0531555531" },
                    { 37, "أبو آية أنور يوسف", "314107", "0531567876" },
                    { 38, "أبو فاطمة ياسر إبراهيم", "314218", "0531580221" },
                    { 39, "أبو زينب كريم إسماعيل", "314329", "0531592566" },
                    { 40, "أبو مريم نبيل أحمد", "314440", "0531604911" },
                    { 41, "أحمد علي محمد", "314551", "0531617256" },
                    { 42, "محمد عمر عبدالله", "314662", "0531629601" },
                    { 43, "يوسف خالد يوسف", "314773", "0531641946" },
                    { 44, "عبدالله سعيد إبراهيم", "314884", "0531654291" },
                    { 45, "عمر حسن إسماعيل", "314995", "0531666636" },
                    { 46, "علي حسين أحمد", "315106", "0531678981" },
                    { 47, "خالد محمود محمد", "315217", "0531691326" },
                    { 48, "سعيد سامي عمر", "315328", "0531703671" },
                    { 49, "إبراهيم أنور عبدالله", "315439", "0531716016" },
                    { 50, "إسماعيل ياسر يوسف", "315550", "0531728361" },
                    { 51, "أبو ليلى خالد إبراهيم", "315661", "0531740706" },
                    { 52, "أبو نور سعيد إسماعيل", "315772", "0531753051" },
                    { 53, "أبو هدى حسن أحمد", "315883", "0531765396" },
                    { 54, "أبو منى حسين محمد", "315994", "0531777741" },
                    { 55, "أبو سارة محمود عمر", "316105", "0531790086" },
                    { 56, "أبو ريم سامي عبدالله", "316216", "0531802431" },
                    { 57, "أبو آية أنور يوسف", "316327", "0531814776" },
                    { 58, "أبو فاطمة ياسر إبراهيم", "316438", "0531827121" },
                    { 59, "أبو زينب كريم إسماعيل", "316549", "0531839466" },
                    { 60, "أبو مريم نبيل أحمد", "316660", "0531851811" },
                    { 61, "أحمد علي محمد", "316771", "0531864156" },
                    { 62, "محمد عمر عبدالله", "316882", "0531876501" },
                    { 63, "يوسف خالد يوسف", "316993", "0531888846" },
                    { 64, "عبدالله سعيد إبراهيم", "317104", "0531901191" },
                    { 65, "عمر حسن إسماعيل", "317215", "0531913536" },
                    { 66, "علي حسين أحمد", "317326", "0531925881" },
                    { 67, "خالد محمود محمد", "317437", "0531938226" },
                    { 68, "سعيد سامي عمر", "317548", "0531950571" },
                    { 69, "إبراهيم أنور عبدالله", "317659", "0531962916" },
                    { 70, "إسماعيل ياسر يوسف", "317770", "0531975261" },
                    { 71, "أبو ليلى خالد إبراهيم", "317881", "0531987606" },
                    { 72, "أبو نور سعيد إسماعيل", "317992", "0531999951" },
                    { 73, "أبو هدى حسن أحمد", "318103", "0532012296" },
                    { 74, "أبو منى حسين محمد", "318214", "0532024641" },
                    { 75, "أبو سارة محمود عمر", "318325", "0532036986" },
                    { 76, "أبو ريم سامي عبدالله", "318436", "0532049331" },
                    { 77, "أبو آية أنور يوسف", "318547", "0532061676" },
                    { 78, "أبو فاطمة ياسر إبراهيم", "318658", "0532074021" },
                    { 79, "أبو زينب كريم إسماعيل", "318769", "0532086366" },
                    { 80, "أبو مريم نبيل أحمد", "318880", "0532098711" },
                    { 81, "أحمد علي محمد", "318991", "0532111056" },
                    { 82, "محمد عمر عبدالله", "319102", "0532123401" },
                    { 83, "يوسف خالد يوسف", "319213", "0532135746" },
                    { 84, "عبدالله سعيد إبراهيم", "319324", "0532148091" },
                    { 85, "عمر حسن إسماعيل", "319435", "0532160436" },
                    { 86, "علي حسين أحمد", "319546", "0532172781" },
                    { 87, "خالد محمود محمد", "319657", "0532185126" },
                    { 88, "سعيد سامي عمر", "319768", "0532197471" },
                    { 89, "إبراهيم أنور عبدالله", "319879", "0532209816" },
                    { 90, "إسماعيل ياسر يوسف", "319990", "0532222161" },
                    { 91, "أبو ليلى خالد إبراهيم", "320101", "0532234506" },
                    { 92, "أبو نور سعيد إسماعيل", "320212", "0532246851" },
                    { 93, "أبو هدى حسن أحمد", "320323", "0532259196" },
                    { 94, "أبو منى حسين محمد", "320434", "0532271541" },
                    { 95, "أبو سارة محمود عمر", "320545", "0532283886" },
                    { 96, "أبو ريم سامي عبدالله", "320656", "0532296231" },
                    { 97, "أبو آية أنور يوسف", "320767", "0532308576" },
                    { 98, "أبو فاطمة ياسر إبراهيم", "320878", "0532320921" },
                    { 99, "أبو زينب كريم إسماعيل", "320989", "0532333266" },
                    { 100, "أبو مريم نبيل أحمد", "321100", "0532345611" }
                });

            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "Id", "Address", "BirthDate", "FullName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "صنعاء", new DateTime(2005, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد محمد", "970111111111" },
                    { 2, "تعز", new DateTime(2004, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم علي", "970111111112" },
                    { 3, "عدن", new DateTime(2006, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد خالد", "970111111113" },
                    { 4, "إب", new DateTime(2005, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سعيد", "970111111114" },
                    { 5, "الحديدة", new DateTime(2003, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد سالم", "970111111115" },
                    { 6, "صنعاء", new DateTime(2004, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالله علي", "970111111116" },
                    { 7, "تعز", new DateTime(2005, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سعيد", "970111111117" },
                    { 8, "عدن", new DateTime(2006, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد محمد", "970111111118" },
                    { 9, "إب", new DateTime(2005, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم خالد", "970111111119" },
                    { 10, "الحديدة", new DateTime(2003, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سعيد", "970111111120" },
                    { 11, "صنعاء", new DateTime(2004, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالرحمن علي", "970111111121" },
                    { 12, "تعز", new DateTime(2005, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان محمد", "970111111122" },
                    { 13, "عدن", new DateTime(2006, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد خالد", "970111111123" },
                    { 14, "إب", new DateTime(2005, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الله", "970111111124" },
                    { 15, "الحديدة", new DateTime(2003, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد علي", "970111111125" },
                    { 16, "صنعاء", new DateTime(2004, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم محمد", "970111111126" },
                    { 17, "تعز", new DateTime(2005, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد عبد الله", "970111111127" },
                    { 18, "عدن", new DateTime(2006, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سعيد", "970111111128" },
                    { 19, "إب", new DateTime(2005, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد علي", "970111111129" },
                    { 20, "الحديدة", new DateTime(2003, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد خالد", "970111111130" },
                    { 21, "صنعاء", new DateTime(2004, 4, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالله سالم", "970111111131" },
                    { 22, "تعز", new DateTime(2005, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان علي", "970111111132" },
                    { 23, "عدن", new DateTime(2006, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد محمد", "970111111133" },
                    { 24, "إب", new DateTime(2005, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111134" },
                    { 25, "الحديدة", new DateTime(2003, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سعيد", "970111111135" },
                    { 26, "صنعاء", new DateTime(2004, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الله", "970111111136" },
                    { 27, "تعز", new DateTime(2005, 2, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سالم", "970111111137" },
                    { 28, "عدن", new DateTime(2006, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سلمان", "970111111138" },
                    { 29, "إب", new DateTime(2005, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111139" },
                    { 30, "الحديدة", new DateTime(2003, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الرحمن", "970111111140" },
                    { 31, "صنعاء", new DateTime(2004, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبد الرحمن خالد", "970111111141" },
                    { 32, "تعز", new DateTime(2005, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان سعيد", "970111111142" },
                    { 33, "عدن", new DateTime(2006, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111143" },
                    { 34, "إب", new DateTime(2005, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الرحمن", "970111111144" },
                    { 35, "الحديدة", new DateTime(2003, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سلمان", "970111111145" },
                    { 36, "صنعاء", new DateTime(2004, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الرحمن", "970111111146" },
                    { 37, "تعز", new DateTime(2005, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد خالد", "970111111147" },
                    { 38, "عدن", new DateTime(2006, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111148" },
                    { 39, "إب", new DateTime(2005, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد سلمان", "970111111149" },
                    { 40, "الحديدة", new DateTime(2003, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الله", "970111111150" },
                    { 41, "صنعاء", new DateTime(2004, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم محمد", "970111111151" },
                    { 42, "تعز", new DateTime(2005, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سعيد", "970111111152" },
                    { 43, "عدن", new DateTime(2006, 3, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سلمان", "970111111153" },
                    { 44, "إب", new DateTime(2005, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111154" },
                    { 45, "الحديدة", new DateTime(2003, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد خالد", "970111111155" },
                    { 46, "صنعاء", new DateTime(2004, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالله محمد", "970111111156" },
                    { 47, "تعز", new DateTime(2005, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان سعيد", "970111111157" },
                    { 48, "عدن", new DateTime(2006, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد خالد", "970111111158" },
                    { 49, "إب", new DateTime(2005, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111159" },
                    { 50, "الحديدة", new DateTime(2003, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سعيد", "970111111160" },
                    { 51, "صنعاء", new DateTime(2004, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الله", "970111111161" },
                    { 52, "تعز", new DateTime(2005, 3, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سلمان", "970111111162" },
                    { 53, "عدن", new DateTime(2006, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سعيد", "970111111163" },
                    { 54, "إب", new DateTime(2005, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111164" },
                    { 55, "الحديدة", new DateTime(2003, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الرحمن", "970111111165" },
                    { 56, "صنعاء", new DateTime(2004, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبد الرحمن خالد", "970111111166" },
                    { 57, "تعز", new DateTime(2005, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان سعيد", "970111111167" },
                    { 58, "عدن", new DateTime(2006, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111168" },
                    { 59, "إب", new DateTime(2005, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الرحمن", "970111111169" },
                    { 60, "الحديدة", new DateTime(2003, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سلمان", "970111111170" },
                    { 61, "صنعاء", new DateTime(2004, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الرحمن", "970111111171" },
                    { 62, "تعز", new DateTime(2005, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد خالد", "970111111172" },
                    { 63, "عدن", new DateTime(2006, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111173" },
                    { 64, "إب", new DateTime(2005, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد سلمان", "970111111174" },
                    { 65, "الحديدة", new DateTime(2003, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الله", "970111111175" },
                    { 66, "صنعاء", new DateTime(2004, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبد الله سالم", "970111111176" },
                    { 67, "تعز", new DateTime(2005, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان محمد", "970111111177" },
                    { 68, "عدن", new DateTime(2006, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد خالد", "970111111178" },
                    { 69, "إب", new DateTime(2005, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الله", "970111111179" },
                    { 70, "الحديدة", new DateTime(2003, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد علي", "970111111180" },
                    { 71, "صنعاء", new DateTime(2004, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم محمد", "970111111181" },
                    { 72, "تعز", new DateTime(2005, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سعيد", "970111111182" },
                    { 73, "عدن", new DateTime(2006, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سلمان", "970111111183" },
                    { 74, "إب", new DateTime(2005, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111184" },
                    { 75, "الحديدة", new DateTime(2003, 11, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد خالد", "970111111185" },
                    { 76, "صنعاء", new DateTime(2004, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبدالله محمد", "970111111186" },
                    { 77, "تعز", new DateTime(2005, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان سعيد", "970111111187" },
                    { 78, "عدن", new DateTime(2006, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد خالد", "970111111188" },
                    { 79, "إب", new DateTime(2005, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111189" },
                    { 80, "الحديدة", new DateTime(2003, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سعيد", "970111111190" },
                    { 81, "صنعاء", new DateTime(2004, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الله", "970111111191" },
                    { 82, "تعز", new DateTime(2005, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد سلمان", "970111111192" },
                    { 83, "عدن", new DateTime(2006, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد سعيد", "970111111193" },
                    { 84, "إب", new DateTime(2005, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111194" },
                    { 85, "الحديدة", new DateTime(2003, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الرحمن", "970111111195" },
                    { 86, "صنعاء", new DateTime(2004, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبد الرحمن خالد", "970111111196" },
                    { 87, "تعز", new DateTime(2005, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان سعيد", "970111111197" },
                    { 88, "عدن", new DateTime(2006, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد أحمد", "970111111198" },
                    { 89, "إب", new DateTime(2005, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الرحمن", "970111111199" },
                    { 90, "الحديدة", new DateTime(2003, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد سلمان", "970111111200" },
                    { 91, "صنعاء", new DateTime(2004, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "سالم عبد الرحمن", "970111111201" },
                    { 92, "تعز", new DateTime(2005, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "محمد خالد", "970111111202" },
                    { 93, "عدن", new DateTime(2006, 2, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد أحمد", "970111111203" },
                    { 94, "إب", new DateTime(2005, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد سلمان", "970111111204" },
                    { 95, "الحديدة", new DateTime(2003, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد عبد الله", "970111111205" },
                    { 96, "صنعاء", new DateTime(2004, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "عبد الله سالم", "970111111206" },
                    { 97, "تعز", new DateTime(2005, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "سلمان محمد", "970111111207" },
                    { 98, "عدن", new DateTime(2006, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "سعيد خالد", "970111111208" },
                    { 99, "إب", new DateTime(2005, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "خالد عبد الله", "970111111209" },
                    { 100, "الحديدة", new DateTime(2003, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "أحمد علي", "970111111210" }
                });

            migrationBuilder.InsertData(
                table: "ActivityImages",
                columns: new[] { "Id", "ActivityId", "ImageUrl" },
                values: new object[,]
                {
                    { 1, 1, "/uploads/activity1_1.jpg" },
                    { 2, 1, "/uploads/activity1_2.jpg" },
                    { 3, 2, "/uploads/activity2_1.jpg" },
                    { 4, 2, "/uploads/activity2_2.jpg" },
                    { 5, 3, "/uploads/activity3_1.jpg" },
                    { 6, 4, "/uploads/activity4_1.jpg" },
                    { 7, 5, "/uploads/activity5_1.jpg" },
                    { 8, 6, "/uploads/activity6_1.jpg" },
                    { 9, 7, "/uploads/activity7_1.jpg" },
                    { 10, 8, "/uploads/activity8_1.jpg" }
                });

            migrationBuilder.InsertData(
                table: "AppreciationAndGrades",
                columns: new[] { "Id", "AppreciationId", "MaximumScore", "MinimumScore" },
                values: new object[,]
                {
                    { 1, 1, 100m, 90m },
                    { 2, 2, 89m, 80m },
                    { 3, 3, 79m, 70m },
                    { 4, 4, 69m, 50m },
                    { 5, 5, 49m, 1m }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmationCode", "EmailConfirmationCodeExpiresAt", "EmailConfirmed", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PersonId", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TeacherId", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "979bc410-d416-43b1-8382-5306904afc21", "admin.com", null, null, true, false, false, null, "ADMIN.COM", "ADMIN", "AQAAAAIAAYagAAAAEPxBGTvUsL8nJ1zyjDI40ZRe1QBs2fPIMQY54MBHCIbWuKQFLBv6vn8TqvuBV8caYg==", 10, null, false, "SECURITY_STAMP_ADMIN", null, false, "admin" },
                    { 2, 0, "eda0c807-24d4-43dd-beb1-a08953cb8174", "user@example.com", null, null, true, false, false, null, "USER1@EXAMPLE.COM", "USER1", "AQAAAAIAAYagAAAAEEGpfojXYvWnLQt8v4S5EUx0oKCqAjtcDj++/00QjCYK5+Hf1NcxTmPCfx5nXFvCwg==", 11, null, false, "SECURITY_STAMP_USER1", null, false, "user" }
                });

            migrationBuilder.InsertData(
                table: "Teacher",
                columns: new[] { "Id", "AmountOfMemorization", "Courses", "Education", "Experience", "IsMojaz", "JobTitle", "MaritalStatus", "MemorizationLevel", "NationalId", "PassportNumber", "PersonID", "UserId" },
                values: new object[,]
                {
                    { 1, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000001", "P100001", 1, 0 },
                    { 2, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000002", "P100002", 2, 0 },
                    { 3, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000003", "P100003", 3, 0 },
                    { 4, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000004", "P100004", 4, 0 },
                    { 5, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000005", "P100005", 5, 0 },
                    { 6, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000006", "P100006", 6, 0 },
                    { 7, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000007", "P100007", 7, 0 },
                    { 8, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000008", "P100008", 8, 0 },
                    { 9, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000009", "P100009", 9, 0 },
                    { 10, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000010", "P100010", 10, 0 },
                    { 11, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000011", "P100011", 11, 0 },
                    { 12, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000012", "P100012", 12, 0 },
                    { 13, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000013", "P100013", 13, 0 },
                    { 14, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000014", "P100014", 14, 0 },
                    { 15, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000015", "P100015", 15, 0 },
                    { 16, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000016", "P100016", 16, 0 },
                    { 17, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000017", "P100017", 17, 0 },
                    { 18, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000018", "P100018", 18, 0 },
                    { 19, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000019", "P100019", 19, 0 },
                    { 20, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000020", "P100020", 20, 0 },
                    { 21, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000100", "P100100", 100, 0 },
                    { 22, "جزء تبارك", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000022", "P100022", 22, 0 },
                    { 23, "خمسة أجزاء", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000023", "P100023", 23, 0 },
                    { 24, "عشرة أجزاء", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000024", "P100024", 24, 0 },
                    { 25, "خمسة عشر جزءًا", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000025", "P100025", 25, 0 },
                    { 26, "عشرون جزءًا", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000026", "P100026", 26, 0 },
                    { 27, "ثلاثون جزءًا", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000027", "P100027", 27, 0 },
                    { 28, "جزء عم", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000028", "P100028", 28, 0 },
                    { 29, "جزء تبارك", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000029", "P100029", 29, 0 },
                    { 30, "خمسة أجزاء", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000030", "P100030", 30, 0 },
                    { 31, "عشرة أجزاء", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000031", "P100031", 31, 0 },
                    { 32, "خمسة عشر جزءًا", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000032", "P100032", 32, 0 },
                    { 33, "عشرون جزءًا", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000033", "P100033", 33, 0 },
                    { 34, "ثلاثون جزءًا", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000034", "P100034", 34, 0 },
                    { 35, "جزء عم", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000035", "P100035", 35, 0 },
                    { 36, "جزء تبارك", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000036", "P100036", 36, 0 },
                    { 37, "خمسة أجزاء", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000037", "P100037", 37, 0 },
                    { 38, "عشرة أجزاء", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000038", "P100038", 38, 0 },
                    { 39, "خمسة عشر جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000039", "P100039", 39, 0 },
                    { 40, "عشرون جزءًا", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000040", "P100040", 40, 0 },
                    { 41, "ثلاثون جزءًا", "الحفظ", "ماجستير", "12 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000041", "P100041", 41, 0 },
                    { 42, "جزء عم", "النحو", "بكالوريوس", "13 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000042", "P100042", 42, 0 },
                    { 43, "جزء تبارك", "القراءات", "دبلوم", "14 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000043", "P100043", 43, 0 },
                    { 44, "خمسة أجزاء", "الأداء القرآني", "ماجستير", "15 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000044", "P100044", 44, 0 },
                    { 45, "عشرة أجزاء", "التجويد", "بكالوريوس", "1 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000045", "P100045", 45, 0 },
                    { 46, "خمسة عشر جزءًا", "الحفظ", "دبلوم", "2 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000046", "P100046", 46, 0 },
                    { 47, "عشرون جزءًا", "النحو", "ماجستير", "3 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000047", "P100047", 47, 0 },
                    { 48, "ثلاثون جزءًا", "القراءات", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000048", "P100048", 48, 0 },
                    { 49, "جزء عم", "الأداء القرآني", "دبلوم", "5 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000049", "P100049", 49, 0 },
                    { 50, "جزء تبارك", "التجويد", "ماجستير", "6 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000050", "P100050", 50, 0 },
                    { 51, "خمسة أجزاء", "الحفظ", "بكالوريوس", "7 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000051", "P100051", 51, 0 },
                    { 52, "عشرة أجزاء", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000052", "P100052", 52, 0 },
                    { 53, "خمسة عشر جزءًا", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000053", "P100053", 53, 0 },
                    { 54, "عشرون جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000054", "P100054", 54, 0 },
                    { 55, "ثلاثون جزءًا", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000055", "P100055", 55, 0 },
                    { 56, "جزء عم", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000056", "P100056", 56, 0 },
                    { 57, "جزء تبارك", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000057", "P100057", 57, 0 },
                    { 58, "خمسة أجزاء", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000058", "P100058", 58, 0 },
                    { 59, "عشرة أجزاء", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000059", "P100059", 59, 0 },
                    { 60, "خمسة عشر جزءًا", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000060", "P100060", 60, 0 },
                    { 61, "عشرون جزءًا", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000061", "P100061", 61, 0 },
                    { 62, "ثلاثون جزءًا", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000062", "P100062", 62, 0 },
                    { 63, "جزء عم", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000063", "P100063", 63, 0 },
                    { 64, "جزء تبارك", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000064", "P100064", 64, 0 },
                    { 65, "خمسة أجزاء", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000065", "P100065", 65, 0 },
                    { 66, "عشرة أجزاء", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000066", "P100066", 66, 0 },
                    { 67, "خمسة عشر جزءًا", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000067", "P100067", 67, 0 },
                    { 68, "عشرون جزءًا", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000068", "P100068", 68, 0 },
                    { 69, "ثلاثون جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000069", "P100069", 69, 0 },
                    { 70, "جزء عم", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000070", "P100070", 70, 0 },
                    { 71, "جزء تبارك", "الحفظ", "ماجستير", "12 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000071", "P100071", 71, 0 },
                    { 72, "خمسة أجزاء", "النحو", "بكالوريوس", "13 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000072", "P100072", 72, 0 },
                    { 73, "عشرة أجزاء", "القراءات", "دبلوم", "14 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000073", "P100073", 73, 0 },
                    { 74, "خمسة عشر جزءًا", "الأداء القرآني", "ماجستير", "15 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000074", "P100074", 74, 0 },
                    { 75, "عشرون جزءًا", "التجويد", "بكالوريوس", "1 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000075", "P100075", 75, 0 },
                    { 76, "ثلاثون جزءًا", "الحفظ", "دبلوم", "2 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000076", "P100076", 76, 0 },
                    { 77, "جزء عم", "النحو", "ماجستير", "3 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000077", "P100077", 77, 0 },
                    { 78, "جزء تبارك", "القراءات", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000078", "P100078", 78, 0 },
                    { 79, "خمسة أجزاء", "الأداء القرآني", "دبلوم", "5 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000079", "P100079", 79, 0 },
                    { 80, "عشرة أجزاء", "التجويد", "ماجستير", "6 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000080", "P100080", 80, 0 },
                    { 81, "خمسة عشر جزءًا", "الحفظ", "بكالوريوس", "7 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000081", "P100081", 81, 0 },
                    { 82, "عشرون جزءًا", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000082", "P100082", 82, 0 },
                    { 83, "ثلاثون جزءًا", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000083", "P100083", 83, 0 },
                    { 84, "جزء عم", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000084", "P100084", 84, 0 },
                    { 85, "جزء تبارك", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000085", "P100085", 85, 0 },
                    { 86, "خمسة أجزاء", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000086", "P100086", 86, 0 },
                    { 87, "عشرة أجزاء", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000087", "P100087", 87, 0 },
                    { 88, "خمسة عشر جزءًا", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000088", "P100088", 88, 0 },
                    { 89, "عشرون جزءًا", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000089", "P100089", 89, 0 },
                    { 90, "ثلاثون جزءًا", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000090", "P100090", 90, 0 },
                    { 91, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000091", "P100091", 91, 0 },
                    { 92, "جزء تبارك", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000092", "P100092", 92, 0 },
                    { 93, "خمسة أجزاء", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000093", "P100093", 93, 0 },
                    { 94, "عشرة أجزاء", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000094", "P100094", 94, 0 },
                    { 95, "خمسة عشر جزءًا", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000095", "P100095", 95, 0 },
                    { 96, "عشرون جزءًا", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000096", "P100096", 96, 0 },
                    { 97, "ثلاثون جزءًا", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000097", "P100097", 97, 0 },
                    { 98, "جزء عم", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000098", "P100098", 98, 0 },
                    { 99, "جزء تبارك", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000099", "P100099", 99, 0 },
                    { 100, "خمسة أجزاء", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "1000000100", "P1000100", 100, 0 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "Halaqa",
                columns: new[] { "Id", "AcademicYearId", "Capacity", "Name", "Period", "Status", "TeacherId" },
                values: new object[,]
                {
                    { 1, 1, 20, "حلقة النور", "صباحي", 1, 1 },
                    { 2, 2, 25, "حلقة الفرقان", "مسائي", 2, 2 },
                    { 3, 3, 18, "حلقة الإيمان", "صباحي", 3, 3 },
                    { 4, 4, 22, "حلقة الهدى", "مسائي", 1, 4 },
                    { 5, 5, 24, "حلقة الفلاح", "صباحي", 2, 5 },
                    { 6, 7, 20, "حلقة التقوى", "مسائي", 3, 6 },
                    { 7, 8, 26, "حلقة البر", "صباحي", 1, 7 },
                    { 8, 1, 21, "حلقة الإحسان", "مسائي", 2, 8 },
                    { 9, 1, 19, "حلقة الصديق", "صباحي", 3, 9 },
                    { 10, 1, 23, "حلقة الفاروق", "مسائي", 1, 10 }
                });

            migrationBuilder.InsertData(
                table: "HalaqaManhaj",
                columns: new[] { "Id", "HalaqaId", "ManahjId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 },
                    { 3, 3, 3 },
                    { 4, 4, 4 },
                    { 5, 5, 5 },
                    { 6, 6, 6 },
                    { 7, 7, 7 },
                    { 8, 8, 8 },
                    { 9, 9, 9 },
                    { 10, 10, 10 }
                });

            migrationBuilder.InsertData(
                table: "Path_Halaqa_Relationship",
                columns: new[] { "Id", "HalaqaId", "MemorizationPathPathId", "PathId" },
                values: new object[,]
                {
                    { 1, 1, 1, 1 },
                    { 2, 2, 2, 2 },
                    { 3, 3, 3, 3 },
                    { 4, 4, 4, 4 },
                    { 5, 5, 5, 5 },
                    { 6, 6, 1, 1 },
                    { 7, 7, 2, 2 },
                    { 8, 8, 3, 3 },
                    { 9, 9, 4, 4 },
                    { 10, 10, 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "Id", "BeginOfMemorize", "CreatedAt", "CurrentEducationalLevel", "CurrentMemorizedJuz", "EducationalQualification", "HalaqaID", "ParentID", "PersonId", "StudentName" },
                values: new object[,]
                {
                    { 1, "سورة الفاتحة", new DateTime(2025, 11, 22, 9, 8, 23, 39, DateTimeKind.Local).AddTicks(7242), "الابتدائية", 2, "صف 2", 1, 1, 1, "أحمد محمد" },
                    { 2, "سورة البقرة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7624), "الابتدائية", 3, "صف 3", 2, 2, 2, "محمد علي" },
                    { 3, "سورة آل عمران", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7681), "الابتدائية", 4, "صف 4", 3, 3, 3, "علي سعيد" },
                    { 4, "سورة النساء", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7690), "الابتدائية", 5, "صف 5", 4, 4, 4, "خالد حسن" },
                    { 5, "سورة المائدة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7698), "الابتدائية", 1, "صف 6", 5, 5, 5, "يوسف إبراهيم" },
                    { 6, "سورة الأنعام", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7705), "الابتدائية", 2, "صف 1", 6, 6, 6, "سليمان حماد" },
                    { 7, "سورة الأعراف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7712), "الابتدائية", 3, "صف 2", 7, 7, 7, "حسن عبدالله" },
                    { 8, "سورة الأنفال", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7719), "الابتدائية", 4, "صف 3", 8, 8, 8, "عمر خالد" },
                    { 9, "سورة التوبة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7726), "الابتدائية", 5, "صف 4", 9, 9, 9, "حمزة محمود" },
                    { 10, "سورة يونس", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7734), "الابتدائية", 1, "صف 5", 10, 10, 10, "ريان ناصر" },
                    { 11, "سورة هود", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7792), "الابتدائية", 2, "صف 6", 1, 11, 11, "عمر سامي" },
                    { 12, "سورة يوسف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7800), "الابتدائية", 3, "صف 1", 2, 12, 12, "زياد رائد" },
                    { 13, "سورة الرعد", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7807), "الابتدائية", 4, "صف 2", 3, 13, 13, "باسل فهد" },
                    { 14, "سورة إبراهيم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7814), "الابتدائية", 5, "صف 3", 4, 14, 14, "طارق سمير" },
                    { 15, "سورة الحجر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7821), "الابتدائية", 1, "صف 4", 5, 15, 15, "سعيد يحيى" },
                    { 16, "سورة النحل", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7828), "الابتدائية", 2, "صف 5", 6, 16, 16, "نادر كمال" },
                    { 17, "سورة الإسراء", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7835), "الابتدائية", 3, "صف 6", 7, 17, 17, "ماهر ربيع" },
                    { 18, "سورة الكهف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7842), "الابتدائية", 4, "صف 1", 8, 18, 18, "مجد وائل" },
                    { 19, "سورة مريم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7849), "الابتدائية", 5, "صف 2", 9, 19, 19, "فارس جمال" },
                    { 20, "سورة طه", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7856), "الابتدائية", 1, "صف 3", 10, 20, 20, "مازن عماد" },
                    { 21, "سورة الأنبياء", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7863), "الابتدائية", 2, "صف 4", 1, 21, 21, "أيمن خالد" },
                    { 22, "سورة الحج", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7870), "الابتدائية", 3, "صف 5", 2, 22, 22, "شادي لطفي" },
                    { 23, "سورة المؤمنون", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7876), "الابتدائية", 4, "صف 6", 3, 23, 23, "قاسم هاني" },
                    { 24, "سورة النور", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7920), "الابتدائية", 5, "صف 1", 4, 24, 24, "حميد فرحان" },
                    { 25, "سورة الفرقان", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7926), "الابتدائية", 1, "صف 2", 5, 25, 25, "طارق نور" },
                    { 26, "سورة الشعراء", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7933), "الابتدائية", 2, "صف 3", 6, 26, 26, "مروان سليم" },
                    { 27, "سورة النمل", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7940), "الابتدائية", 3, "صف 4", 7, 27, 27, "رائد كاظم" },
                    { 28, "سورة القصص", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7948), "الابتدائية", 4, "صف 5", 8, 28, 28, "نبيل عاطف" },
                    { 29, "سورة العنكبوت", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7955), "الابتدائية", 5, "صف 6", 9, 29, 29, "طارق مصطفى" },
                    { 30, "سورة الروم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7977), "الابتدائية", 1, "صف 1", 10, 30, 30, "زهير أيمن" },
                    { 31, "سورة لقمان", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7984), "الابتدائية", 2, "صف 2", 1, 31, 31, "فهد وهّاب" },
                    { 32, "سورة السجدة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7991), "الابتدائية", 3, "صف 3", 2, 32, 32, "نواف خليل" },
                    { 33, "سورة الأحزاب", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7999), "الابتدائية", 4, "صف 4", 3, 33, 33, "جواد لطفي" },
                    { 34, "سورة سبأ", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8006), "الابتدائية", 5, "صف 5", 4, 34, 34, "صالح عزيز" },
                    { 35, "سورة فاطر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8013), "الابتدائية", 1, "صف 6", 5, 35, 35, "ياسر مروان" },
                    { 36, "سورة يس", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8057), "الابتدائية", 2, "صف 1", 6, 36, 36, "أيمن راضي" },
                    { 37, "سورة الصافات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8095), "الابتدائية", 3, "صف 2", 7, 37, 37, "رفيق توفيق" },
                    { 38, "سورة ص", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8103), "الابتدائية", 4, "صف 3", 8, 38, 38, "أنس قيس" },
                    { 39, "سورة الزمر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8110), "الابتدائية", 5, "صف 4", 9, 39, 39, "سعد رمزي" },
                    { 40, "سورة غافر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8116), "الابتدائية", 1, "صف 5", 10, 40, 40, "مراد شاكر" },
                    { 41, "سورة فصلت", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8123), "الابتدائية", 2, "صف 6", 1, 41, 41, "كريم مرسي" },
                    { 42, "سورة الشورى", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8130), "الابتدائية", 3, "صف 1", 2, 42, 42, "وليد شهاب" },
                    { 43, "سورة الزخرف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8137), "الابتدائية", 4, "صف 2", 3, 43, 43, "علاء نادر" },
                    { 44, "سورة الدخان", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8144), "الابتدائية", 5, "صف 3", 4, 44, 44, "نبيل أيوب" },
                    { 45, "سورة الجاثية", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8151), "الابتدائية", 1, "صف 4", 5, 45, 45, "عادل ياسر" },
                    { 46, "سورة الأحقاف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8158), "الابتدائية", 2, "صف 5", 6, 46, 46, "حازم ربيع" },
                    { 47, "سورة محمد", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8165), "الابتدائية", 3, "صف 6", 7, 47, 47, "عدنان فوزي" },
                    { 48, "سورة الفتح", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8173), "الابتدائية", 4, "صف 1", 8, 48, 48, "ريان فؤاد" },
                    { 49, "سورة الحجرات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8214), "الابتدائية", 5, "صف 2", 9, 49, 49, "زياد ربيع" },
                    { 50, "سورة ق", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8222), "الابتدائية", 1, "صف 3", 10, 50, 50, "سامي بشير" },
                    { 51, "سورة الذاريات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8229), "الابتدائية", 2, "صف 4", 1, 51, 51, "بلال قاسم" },
                    { 52, "سورة الطور", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8236), "الابتدائية", 3, "صف 5", 2, 52, 52, "رامي سليم" },
                    { 53, "سورة النجم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8243), "الابتدائية", 4, "صف 6", 3, 53, 53, "زياد عادل" },
                    { 54, "سورة القمر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8250), "الابتدائية", 5, "صف 1", 4, 54, 54, "قاسم سيف" },
                    { 55, "سورة الرحمن", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8258), "الابتدائية", 1, "صف 2", 5, 55, 55, "كامل منير" },
                    { 56, "سورة الواقعة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8265), "الابتدائية", 2, "صف 3", 6, 56, 56, "زين العابدين" },
                    { 57, "سورة الحديد", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8272), "الابتدائية", 3, "صف 4", 7, 57, 57, "مصطفى نصر" },
                    { 58, "سورة المجادلة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8279), "الابتدائية", 4, "صف 5", 8, 58, 58, "منصور جميل" },
                    { 59, "سورة الحشر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8286), "الابتدائية", 5, "صف 6", 9, 59, 59, "عدي حسان" },
                    { 60, "سورة الممتحنة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8293), "الابتدائية", 1, "صف 1", 10, 60, 60, "جمال توفيق" },
                    { 61, "سورة الصف", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8300), "الابتدائية", 2, "صف 2", 1, 61, 61, "مؤمن فؤاد" },
                    { 62, "سورة الجمعة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8336), "الابتدائية", 3, "صف 3", 2, 62, 62, "حميد بلال" },
                    { 63, "سورة المنافقون", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8344), "الابتدائية", 4, "صف 4", 3, 63, 63, "طارق نوح" },
                    { 64, "سورة التغابن", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8351), "الابتدائية", 5, "صف 5", 4, 64, 64, "نزار رهام" },
                    { 65, "سورة الطلاق", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8358), "الابتدائية", 1, "صف 6", 5, 65, 65, "سعدي جابر" },
                    { 66, "سورة التحريم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8365), "الابتدائية", 2, "صف 1", 6, 66, 66, "ريان عامر" },
                    { 67, "سورة الملك", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8372), "الابتدائية", 3, "صف 2", 7, 67, 67, "ناصر كمال" },
                    { 68, "سورة القلم", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8379), "الابتدائية", 4, "صف 3", 8, 68, 68, "ساري ثابت" },
                    { 69, "سورة الحاقة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8387), "الابتدائية", 5, "صف 4", 9, 69, 69, "مؤنس جلال" },
                    { 70, "سورة المعارج", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8394), "الابتدائية", 1, "صف 5", 10, 70, 70, "منيب ربيع" },
                    { 71, "سورة نوح", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8401), "الابتدائية", 2, "صف 6", 1, 71, 71, "كامل وسيم" },
                    { 72, "سورة الجن", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8408), "الابتدائية", 3, "صف 1", 2, 72, 72, "سلیم جمال" },
                    { 73, "سورة المزمل", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8415), "الابتدائية", 4, "صف 2", 3, 73, 73, "بدر علي" },
                    { 74, "سورة المدثر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8422), "الابتدائية", 5, "صف 3", 4, 74, 74, "يوسف نديم" },
                    { 75, "سورة القيامة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8463), "الابتدائية", 1, "صف 4", 5, 75, 75, "وائل بشار" },
                    { 76, "سورة الإنسان", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8470), "الابتدائية", 2, "صف 5", 6, 76, 76, "سليم داود" },
                    { 77, "سورة المرسلات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8479), "الابتدائية", 3, "صف 6", 7, 77, 77, "يوسف ناصر" },
                    { 78, "سورة النبأ", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8486), "الابتدائية", 4, "صف 1", 8, 78, 78, "عدي رفيق" },
                    { 79, "سورة النازعات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8493), "الابتدائية", 5, "صف 2", 9, 79, 79, "حيدر عمار" },
                    { 80, "سورة عبس", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8500), "الابتدائية", 1, "صف 3", 10, 80, 80, "تهامي ماهر" },
                    { 81, "سورة التكوير", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8507), "الابتدائية", 2, "صف 4", 1, 81, 81, "عز الدين" },
                    { 82, "سورة الانفطار", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8514), "الابتدائية", 3, "صف 5", 2, 82, 82, "صهيب محمود" },
                    { 83, "سورة المطففين", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8521), "الابتدائية", 4, "صف 6", 3, 83, 83, "قيس هاشم" },
                    { 84, "سورة الانشقاق", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8528), "الابتدائية", 5, "صف 1", 4, 84, 84, "عبد الرحيم" },
                    { 85, "سورة البروج", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8535), "الابتدائية", 1, "صف 2", 5, 85, 85, "نور الدين" },
                    { 86, "سورة الطارق", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8542), "الابتدائية", 2, "صف 3", 6, 86, 86, "فتحي علي" },
                    { 87, "سورة الأعلى", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8549), "الابتدائية", 3, "صف 4", 7, 87, 87, "غسان كامل" },
                    { 88, "سورة الغاشية", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8584), "الابتدائية", 4, "صف 5", 8, 88, 88, "زياد ماهر" },
                    { 89, "سورة الفجر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8592), "الابتدائية", 5, "صف 6", 9, 89, 89, "حسان فايز" },
                    { 90, "سورة البلد", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8599), "الابتدائية", 1, "صف 1", 10, 90, 90, "أسامة رفعت" },
                    { 91, "سورة الشمس", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8605), "الابتدائية", 2, "صف 2", 1, 91, 91, "لطفي صادق" },
                    { 92, "سورة الليل", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8613), "الابتدائية", 3, "صف 3", 2, 92, 92, "معتز وديع" },
                    { 93, "سورة الضحى", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8620), "الابتدائية", 4, "صف 4", 3, 93, 93, "مهند رعد" },
                    { 94, "سورة الشرح", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8627), "الابتدائية", 5, "صف 5", 4, 94, 94, "رامي توفيق" },
                    { 95, "سورة التين", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8635), "الابتدائية", 1, "صف 6", 5, 95, 95, "مؤمن صلاح" },
                    { 96, "سورة العلق", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8641), "الابتدائية", 2, "صف 1", 6, 96, 96, "بشير رفاعي" },
                    { 97, "سورة القدر", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8648), "الابتدائية", 3, "صف 2", 7, 97, 97, "إياد قندي" },
                    { 98, "سورة البينة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8670), "الابتدائية", 4, "صف 3", 8, 98, 98, "عابد نزار" },
                    { 99, "سورة الزلزلة", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8676), "الابتدائية", 5, "صف 4", 9, 99, 99, "نزار كريم" },
                    { 100, "سورة العاديات", new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8684), "الابتدائية", 1, "صف 5", 10, 100, 100, "مختار جابر" }
                });

            migrationBuilder.InsertData(
                table: "StudentAttendance",
                columns: new[] { "Id", "AttendanceStatus", "HalaqaId", "StudentId", "date" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, new DateOnly(2023, 12, 31) },
                    { 2, 2, 2, 2, new DateOnly(2023, 12, 30) },
                    { 3, 3, 3, 3, new DateOnly(2023, 12, 29) },
                    { 4, 1, 4, 4, new DateOnly(2023, 12, 28) },
                    { 5, 2, 5, 5, new DateOnly(2023, 12, 27) },
                    { 6, 3, 6, 6, new DateOnly(2023, 12, 26) },
                    { 7, 1, 7, 7, new DateOnly(2023, 12, 25) },
                    { 8, 2, 8, 8, new DateOnly(2023, 12, 24) },
                    { 9, 3, 9, 9, new DateOnly(2023, 12, 23) },
                    { 10, 1, 10, 10, new DateOnly(2023, 12, 22) },
                    { 11, 2, 1, 11, new DateOnly(2023, 12, 21) },
                    { 12, 3, 2, 12, new DateOnly(2023, 12, 20) },
                    { 13, 1, 3, 13, new DateOnly(2023, 12, 19) },
                    { 14, 2, 4, 14, new DateOnly(2023, 12, 18) },
                    { 15, 3, 5, 15, new DateOnly(2023, 12, 17) },
                    { 16, 1, 6, 16, new DateOnly(2023, 12, 16) },
                    { 17, 2, 7, 17, new DateOnly(2023, 12, 15) },
                    { 18, 3, 8, 18, new DateOnly(2023, 12, 14) },
                    { 19, 1, 9, 19, new DateOnly(2023, 12, 13) },
                    { 20, 2, 10, 20, new DateOnly(2023, 12, 12) },
                    { 21, 3, 1, 21, new DateOnly(2023, 12, 11) },
                    { 22, 1, 2, 22, new DateOnly(2023, 12, 10) },
                    { 23, 2, 3, 23, new DateOnly(2023, 12, 9) },
                    { 24, 3, 4, 24, new DateOnly(2023, 12, 8) },
                    { 25, 1, 5, 25, new DateOnly(2023, 12, 7) },
                    { 26, 2, 6, 26, new DateOnly(2023, 12, 6) },
                    { 27, 3, 7, 27, new DateOnly(2023, 12, 5) },
                    { 28, 1, 8, 28, new DateOnly(2023, 12, 4) },
                    { 29, 2, 9, 29, new DateOnly(2023, 12, 3) },
                    { 30, 3, 10, 30, new DateOnly(2023, 12, 2) },
                    { 31, 1, 1, 31, new DateOnly(2023, 12, 1) },
                    { 32, 2, 2, 32, new DateOnly(2023, 11, 30) },
                    { 33, 3, 3, 33, new DateOnly(2023, 11, 29) },
                    { 34, 1, 4, 34, new DateOnly(2023, 11, 28) },
                    { 35, 2, 5, 35, new DateOnly(2023, 11, 27) },
                    { 36, 3, 6, 36, new DateOnly(2023, 11, 26) },
                    { 37, 1, 7, 37, new DateOnly(2023, 11, 25) },
                    { 38, 2, 8, 38, new DateOnly(2023, 11, 24) },
                    { 39, 3, 9, 39, new DateOnly(2023, 11, 23) },
                    { 40, 1, 10, 40, new DateOnly(2023, 11, 22) },
                    { 41, 2, 1, 41, new DateOnly(2023, 11, 21) },
                    { 42, 3, 2, 42, new DateOnly(2023, 11, 20) },
                    { 43, 1, 3, 43, new DateOnly(2023, 11, 19) },
                    { 44, 2, 4, 44, new DateOnly(2023, 11, 18) },
                    { 45, 3, 5, 45, new DateOnly(2023, 11, 17) },
                    { 46, 1, 6, 46, new DateOnly(2023, 11, 16) },
                    { 47, 2, 7, 47, new DateOnly(2023, 11, 15) },
                    { 48, 3, 8, 48, new DateOnly(2023, 11, 14) },
                    { 49, 1, 9, 49, new DateOnly(2023, 11, 13) },
                    { 50, 2, 10, 50, new DateOnly(2023, 11, 12) },
                    { 51, 3, 1, 51, new DateOnly(2023, 11, 11) },
                    { 52, 1, 2, 52, new DateOnly(2023, 11, 10) },
                    { 53, 2, 3, 53, new DateOnly(2023, 11, 9) },
                    { 54, 3, 4, 54, new DateOnly(2023, 11, 8) },
                    { 55, 1, 5, 55, new DateOnly(2023, 11, 7) },
                    { 56, 2, 6, 56, new DateOnly(2023, 11, 6) },
                    { 57, 3, 7, 57, new DateOnly(2023, 11, 5) },
                    { 58, 1, 8, 58, new DateOnly(2023, 11, 4) },
                    { 59, 2, 9, 59, new DateOnly(2023, 11, 3) },
                    { 60, 3, 10, 60, new DateOnly(2023, 11, 2) },
                    { 61, 1, 1, 61, new DateOnly(2023, 11, 1) },
                    { 62, 2, 2, 62, new DateOnly(2023, 10, 31) },
                    { 63, 3, 3, 63, new DateOnly(2023, 10, 30) },
                    { 64, 1, 4, 64, new DateOnly(2023, 10, 29) },
                    { 65, 2, 5, 65, new DateOnly(2023, 10, 28) },
                    { 66, 3, 6, 66, new DateOnly(2023, 10, 27) },
                    { 67, 1, 7, 67, new DateOnly(2023, 10, 26) },
                    { 68, 2, 8, 68, new DateOnly(2023, 10, 25) },
                    { 69, 3, 9, 69, new DateOnly(2023, 10, 24) },
                    { 70, 1, 10, 70, new DateOnly(2023, 10, 23) },
                    { 71, 2, 1, 71, new DateOnly(2023, 10, 22) },
                    { 72, 3, 2, 72, new DateOnly(2023, 10, 21) },
                    { 73, 1, 3, 73, new DateOnly(2023, 10, 20) },
                    { 74, 2, 4, 74, new DateOnly(2023, 10, 19) },
                    { 75, 3, 5, 75, new DateOnly(2023, 10, 18) },
                    { 76, 1, 6, 76, new DateOnly(2023, 10, 17) },
                    { 77, 2, 7, 77, new DateOnly(2023, 10, 16) },
                    { 78, 3, 8, 78, new DateOnly(2023, 10, 15) },
                    { 79, 1, 9, 79, new DateOnly(2023, 10, 14) },
                    { 80, 2, 10, 80, new DateOnly(2023, 10, 13) },
                    { 81, 3, 1, 81, new DateOnly(2023, 10, 12) },
                    { 82, 1, 2, 82, new DateOnly(2023, 10, 11) },
                    { 83, 2, 3, 83, new DateOnly(2023, 10, 10) },
                    { 84, 3, 4, 84, new DateOnly(2023, 10, 9) },
                    { 85, 1, 5, 85, new DateOnly(2023, 10, 8) },
                    { 86, 2, 6, 86, new DateOnly(2023, 10, 7) },
                    { 87, 3, 7, 87, new DateOnly(2023, 10, 6) },
                    { 88, 1, 8, 88, new DateOnly(2023, 10, 5) },
                    { 89, 2, 9, 89, new DateOnly(2023, 10, 4) },
                    { 90, 3, 10, 90, new DateOnly(2023, 10, 3) },
                    { 91, 1, 1, 91, new DateOnly(2023, 10, 2) },
                    { 92, 2, 2, 92, new DateOnly(2023, 10, 1) },
                    { 93, 3, 3, 93, new DateOnly(2023, 9, 30) },
                    { 94, 1, 4, 94, new DateOnly(2023, 9, 29) },
                    { 95, 2, 5, 95, new DateOnly(2023, 9, 28) },
                    { 96, 3, 6, 96, new DateOnly(2023, 9, 27) },
                    { 97, 1, 7, 97, new DateOnly(2023, 9, 26) },
                    { 98, 2, 8, 98, new DateOnly(2023, 9, 25) },
                    { 99, 3, 9, 99, new DateOnly(2023, 9, 24) },
                    { 100, 1, 10, 100, new DateOnly(2023, 9, 23) },
                    { 101, 2, 1, 1, new DateOnly(2023, 9, 22) },
                    { 102, 3, 2, 2, new DateOnly(2023, 9, 21) },
                    { 103, 1, 3, 3, new DateOnly(2023, 9, 20) },
                    { 104, 2, 4, 4, new DateOnly(2023, 9, 19) },
                    { 105, 3, 5, 5, new DateOnly(2023, 9, 18) },
                    { 106, 1, 6, 6, new DateOnly(2023, 9, 17) },
                    { 107, 2, 7, 7, new DateOnly(2023, 9, 16) },
                    { 108, 3, 8, 8, new DateOnly(2023, 9, 15) },
                    { 109, 1, 9, 9, new DateOnly(2023, 9, 14) },
                    { 110, 2, 10, 10, new DateOnly(2023, 9, 13) },
                    { 111, 3, 1, 11, new DateOnly(2023, 9, 12) },
                    { 112, 1, 2, 12, new DateOnly(2023, 9, 11) },
                    { 113, 2, 3, 13, new DateOnly(2023, 9, 10) },
                    { 114, 3, 4, 14, new DateOnly(2023, 9, 9) },
                    { 115, 1, 5, 15, new DateOnly(2023, 9, 8) },
                    { 116, 2, 6, 16, new DateOnly(2023, 9, 7) },
                    { 117, 3, 7, 17, new DateOnly(2023, 9, 6) },
                    { 118, 1, 8, 18, new DateOnly(2023, 9, 5) },
                    { 119, 2, 9, 19, new DateOnly(2023, 9, 4) },
                    { 120, 3, 10, 20, new DateOnly(2023, 9, 3) },
                    { 121, 1, 1, 21, new DateOnly(2023, 9, 2) },
                    { 122, 2, 2, 22, new DateOnly(2023, 9, 1) },
                    { 123, 3, 3, 23, new DateOnly(2023, 8, 31) },
                    { 124, 1, 4, 24, new DateOnly(2023, 8, 30) },
                    { 125, 2, 5, 25, new DateOnly(2023, 8, 29) },
                    { 126, 3, 6, 26, new DateOnly(2023, 8, 28) },
                    { 127, 1, 7, 27, new DateOnly(2023, 8, 27) },
                    { 128, 2, 8, 28, new DateOnly(2023, 8, 26) },
                    { 129, 3, 9, 29, new DateOnly(2023, 8, 25) },
                    { 130, 1, 10, 30, new DateOnly(2023, 8, 24) },
                    { 131, 2, 1, 31, new DateOnly(2023, 8, 23) },
                    { 132, 3, 2, 32, new DateOnly(2023, 8, 22) },
                    { 133, 1, 3, 33, new DateOnly(2023, 8, 21) },
                    { 134, 2, 4, 34, new DateOnly(2023, 8, 20) },
                    { 135, 3, 5, 35, new DateOnly(2023, 8, 19) },
                    { 136, 1, 6, 36, new DateOnly(2023, 8, 18) },
                    { 137, 2, 7, 37, new DateOnly(2023, 8, 17) },
                    { 138, 3, 8, 38, new DateOnly(2023, 8, 16) },
                    { 139, 1, 9, 39, new DateOnly(2023, 8, 15) },
                    { 140, 2, 10, 40, new DateOnly(2023, 8, 14) },
                    { 141, 3, 1, 41, new DateOnly(2023, 8, 13) },
                    { 142, 1, 2, 42, new DateOnly(2023, 8, 12) },
                    { 143, 2, 3, 43, new DateOnly(2023, 8, 11) },
                    { 144, 3, 4, 44, new DateOnly(2023, 8, 10) },
                    { 145, 1, 5, 45, new DateOnly(2023, 8, 9) },
                    { 146, 2, 6, 46, new DateOnly(2023, 8, 8) },
                    { 147, 3, 7, 47, new DateOnly(2023, 8, 7) },
                    { 148, 1, 8, 48, new DateOnly(2023, 8, 6) },
                    { 149, 2, 9, 49, new DateOnly(2023, 8, 5) },
                    { 150, 3, 10, 50, new DateOnly(2023, 8, 4) },
                    { 151, 1, 1, 51, new DateOnly(2023, 8, 3) },
                    { 152, 2, 2, 52, new DateOnly(2023, 8, 2) },
                    { 153, 3, 3, 53, new DateOnly(2023, 8, 1) },
                    { 154, 1, 4, 54, new DateOnly(2023, 7, 31) },
                    { 155, 2, 5, 55, new DateOnly(2023, 7, 30) },
                    { 156, 3, 6, 56, new DateOnly(2023, 7, 29) },
                    { 157, 1, 7, 57, new DateOnly(2023, 7, 28) },
                    { 158, 2, 8, 58, new DateOnly(2023, 7, 27) },
                    { 159, 3, 9, 59, new DateOnly(2023, 7, 26) },
                    { 160, 1, 10, 60, new DateOnly(2023, 7, 25) },
                    { 161, 2, 1, 61, new DateOnly(2023, 7, 24) },
                    { 162, 3, 2, 62, new DateOnly(2023, 7, 23) },
                    { 163, 1, 3, 63, new DateOnly(2023, 7, 22) },
                    { 164, 2, 4, 64, new DateOnly(2023, 7, 21) },
                    { 165, 3, 5, 65, new DateOnly(2023, 7, 20) },
                    { 166, 1, 6, 66, new DateOnly(2023, 7, 19) },
                    { 167, 2, 7, 67, new DateOnly(2023, 7, 18) },
                    { 168, 3, 8, 68, new DateOnly(2023, 7, 17) },
                    { 169, 1, 9, 69, new DateOnly(2023, 7, 16) },
                    { 170, 2, 10, 70, new DateOnly(2023, 7, 15) },
                    { 171, 3, 1, 71, new DateOnly(2023, 7, 14) },
                    { 172, 1, 2, 72, new DateOnly(2023, 7, 13) },
                    { 173, 2, 3, 73, new DateOnly(2023, 7, 12) },
                    { 174, 3, 4, 74, new DateOnly(2023, 7, 11) },
                    { 175, 1, 5, 75, new DateOnly(2023, 7, 10) },
                    { 176, 2, 6, 76, new DateOnly(2023, 7, 9) },
                    { 177, 3, 7, 77, new DateOnly(2023, 7, 8) },
                    { 178, 1, 8, 78, new DateOnly(2023, 7, 7) },
                    { 179, 2, 9, 79, new DateOnly(2023, 7, 6) },
                    { 180, 3, 10, 80, new DateOnly(2023, 7, 5) },
                    { 181, 1, 1, 81, new DateOnly(2023, 7, 4) },
                    { 182, 2, 2, 82, new DateOnly(2023, 7, 3) },
                    { 183, 3, 3, 83, new DateOnly(2023, 7, 2) },
                    { 184, 1, 4, 84, new DateOnly(2023, 7, 1) },
                    { 185, 2, 5, 85, new DateOnly(2023, 6, 30) },
                    { 186, 3, 6, 86, new DateOnly(2023, 6, 29) },
                    { 187, 1, 7, 87, new DateOnly(2023, 6, 28) },
                    { 188, 2, 8, 88, new DateOnly(2023, 6, 27) },
                    { 189, 3, 9, 89, new DateOnly(2023, 6, 26) },
                    { 190, 1, 10, 90, new DateOnly(2023, 6, 25) },
                    { 191, 2, 1, 91, new DateOnly(2023, 6, 24) },
                    { 192, 3, 2, 92, new DateOnly(2023, 6, 23) },
                    { 193, 1, 3, 93, new DateOnly(2023, 6, 22) },
                    { 194, 2, 4, 94, new DateOnly(2023, 6, 21) },
                    { 195, 3, 5, 95, new DateOnly(2023, 6, 20) },
                    { 196, 1, 6, 96, new DateOnly(2023, 6, 19) },
                    { 197, 2, 7, 97, new DateOnly(2023, 6, 18) },
                    { 198, 3, 8, 98, new DateOnly(2023, 6, 17) },
                    { 199, 1, 9, 99, new DateOnly(2023, 6, 16) },
                    { 200, 2, 10, 100, new DateOnly(2023, 6, 15) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivityImages_ActivityId",
                table: "ActivityImages",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_AppreciationId",
                table: "AppreciationAndGrades",
                column: "AppreciationId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PersonId",
                table: "AspNetUsers",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TeacherId",
                table: "AspNetUsers",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_DailyMemorizationId",
                table: "DailyMemorizationMistakes",
                column: "DailyMemorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_MistakeTypeId",
                table: "DailyMemorizationMistakes",
                column: "MistakeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizations_AppreciationId",
                table: "DailyMemorizations",
                column: "AppreciationId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizations_StudentId",
                table: "DailyMemorizations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_DailyReviewId",
                table: "DailyReviewMistakes",
                column: "DailyReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_MistakeTypeId",
                table: "DailyReviewMistakes",
                column: "MistakeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviews_AppreciationId",
                table: "DailyReviews",
                column: "AppreciationId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviews_StudentID",
                table: "DailyReviews",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ExamTypeId",
                table: "Exam",
                column: "ExamTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_HalaqaId",
                table: "Exam",
                column: "HalaqaId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ManhajId",
                table: "Exam",
                column: "ManhajId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_StudentId",
                table: "Exam",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Halaqa_AcademicYearId",
                table: "Halaqa",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Halaqa_TeacherId",
                table: "Halaqa",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_HalaqaManhaj_HalaqaId",
                table: "HalaqaManhaj",
                column: "HalaqaId");

            migrationBuilder.CreateIndex(
                name: "IX_HalaqaManhaj_ManhajId",
                table: "HalaqaManhaj",
                column: "ManahjId");

            migrationBuilder.CreateIndex(
                name: "IX_Manhaj_StudentId",
                table: "Manhaj",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Path_Halaqa_Relationship_HalaqaID",
                table: "Path_Halaqa_Relationship",
                column: "HalaqaId");

            migrationBuilder.CreateIndex(
                name: "IX_Path_Halaqa_Relationship_MemorizationPathPathId",
                table: "Path_Halaqa_Relationship",
                column: "MemorizationPathPathId");

            migrationBuilder.CreateIndex(
                name: "IX_Student_HalaqaId",
                table: "Student",
                column: "HalaqaID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_ParentId",
                table: "Student",
                column: "ParentID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_PersonId",
                table: "Student",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendance_StudentId",
                table: "StudentAttendance",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "UQ_StudentAttendance_Composite",
                table: "StudentAttendance",
                columns: new[] { "HalaqaId", "StudentId", "date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentExam_AppreciationId",
                table: "StudentExam",
                column: "AppreciationId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExam_ExamId",
                table: "StudentExam",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExam_StudentId",
                table: "StudentExam",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamMistakes_MemorizationExamExamId",
                table: "StudentExamMistakes",
                column: "MemorizationExamExamId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamMistakes_MistakeTypeId",
                table: "StudentExamMistakes",
                column: "MistakeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentExamMistakes_StudentMemorizationExamId",
                table: "StudentExamMistakes",
                column: "StudentMemorizationExamId");



            migrationBuilder.CreateIndex(
                name: "IX_Teacher_UserId",
                table: "Teacher",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivityImages");

            migrationBuilder.DropTable(
                name: "AppreciationAndGrades");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CenterMarks");

            migrationBuilder.DropTable(
                name: "CenterRequests");

            migrationBuilder.DropTable(
                name: "DailyMemorizationMistakes");

            migrationBuilder.DropTable(
                name: "DailyReviewMistakes");

            migrationBuilder.DropTable(
                name: "HalaqaManhaj");

            migrationBuilder.DropTable(
                name: "NotificationLog");

            migrationBuilder.DropTable(
                name: "NotificationSchedule");

            migrationBuilder.DropTable(
                name: "Path_Halaqa_Relationship");

            migrationBuilder.DropTable(
                name: "StudentAttendance");

            migrationBuilder.DropTable(
                name: "StudentExamMistakes");

            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DailyMemorizations");

            migrationBuilder.DropTable(
                name: "DailyReviews");

            migrationBuilder.DropTable(
                name: "MemorizationPath");

            migrationBuilder.DropTable(
                name: "MemorizationExams");

            migrationBuilder.DropTable(
                name: "MistakeType");

            migrationBuilder.DropTable(
                name: "StudentMemorizationExams");

            migrationBuilder.DropTable(
                name: "StudentExam");

            migrationBuilder.DropTable(
                name: "Appreciation");

            migrationBuilder.DropTable(
                name: "Exam");

            migrationBuilder.DropTable(
                name: "ExamType");

            migrationBuilder.DropTable(
                name: "Manhaj");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Parents");

            migrationBuilder.DropTable(
                name: "Halaqa");

            migrationBuilder.DropTable(
                name: "AcademicYear");

            migrationBuilder.DropTable(
                name: "Teacher");

            migrationBuilder.DropTable(
                name: "People");
        }
    }
}
