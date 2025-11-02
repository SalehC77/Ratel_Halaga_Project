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
                    AcademicYearID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYear = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DateOfBeginYear = table.Column<DateOnly>(type: "date", nullable: true),
                    DateOfEndYear = table.Column<DateOnly>(type: "date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    StudentRegistrationSuspensionDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYear", x => x.AcademicYearID);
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
                name: "Appreciations",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppreciationName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appreciations", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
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
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Degree = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ExamType__3214EC07DA73FC26", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GradesType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradesType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "LeaderboardCriteria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    RoleType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Metric = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Weight = table.Column<decimal>(type: "decimal(5,2)", nullable: false, defaultValue: 1.0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Leaderbo__3214EC07D3FE0728", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MemorizationPath",
                columns: table => new
                {
                    PathID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemorizeFrom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MemorizeTo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemorizationPath", x => x.PathID);
                });

            migrationBuilder.CreateTable(
                name: "MistakeType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Degree = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MistakeT__3214EC07AFBE361D", x => x.Id);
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
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    ParentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    WhatsUpNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parents", x => x.ParentID);
                });

            migrationBuilder.CreateTable(
                name: "People",
                columns: table => new
                {
                    PersonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_People", x => x.PersonId);
                });

            migrationBuilder.CreateTable(
                name: "ActivitiesImages",
                columns: table => new
                {
                    ActivityImageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageURL = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    ActivityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivitiesImages", x => x.ActivityImageID);
                    table.ForeignKey(
                        name: "FK_ActivitiesImages_Activities_ActivityId",
                        column: x => x.ActivityId,
                        principalTable: "Activities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                name: "AppreciationAndGrades",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppreciationID = table.Column<int>(type: "int", nullable: false),
                    GradeTypeID = table.Column<int>(type: "int", nullable: false),
                    MinimumScore = table.Column<int>(type: "int", nullable: false),
                    MaximumScore = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppreciationAndGrades", x => x.ID);
                    table.ForeignKey(
                        name: "FK_AppreciationAndGrades_Appreciations_AppreciationID",
                        column: x => x.AppreciationID,
                        principalTable: "Appreciations",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                        column: x => x.GradeTypeID,
                        principalTable: "GradesType",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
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
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teacher",
                columns: table => new
                {
                    TeacherID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AmountOfMemorization = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PersonID = table.Column<int>(type: "int", nullable: true),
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
                    table.PrimaryKey("PK_Teacher", x => x.TeacherID);
                    table.ForeignKey(
                        name: "FK_Teacher_Person",
                        column: x => x.PersonID,
                        principalTable: "People",
                        principalColumn: "PersonId");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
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
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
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
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                name: "Halaqa",
                columns: table => new
                {
                    HalaqaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Period = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    AcademicYearID = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halaqa", x => x.HalaqaID);
                    table.ForeignKey(
                        name: "FK_Halaqa_AcademicYear_AcademicYearID",
                        column: x => x.AcademicYearID,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Halaqa_Teacher_TeacherID",
                        column: x => x.TeacherID,
                        principalTable: "Teacher",
                        principalColumn: "TeacherID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherAttendance",
                columns: table => new
                {
                    TeacherAttendanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<int>(type: "int", maxLength: 20, nullable: false),
                    RecordedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherAttendance", x => x.TeacherAttendanceID);
                    table.ForeignKey(
                        name: "FK_TeacherAttendance_Teacher_TeacherID",
                        column: x => x.TeacherID,
                        principalTable: "Teacher",
                        principalColumn: "TeacherID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Path_Halaqa_Relationship",
                columns: table => new
                {
                    PathHalaqaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PathID = table.Column<int>(type: "int", nullable: false),
                    HalaqaID = table.Column<int>(type: "int", nullable: false),
                    MemorizationPathPathId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Path_Halaqa_Relationship", x => x.PathHalaqaID);
                    table.ForeignKey(
                        name: "FK_Path_Halaqa_Relationship_Halaqa_HalaqaID",
                        column: x => x.HalaqaID,
                        principalTable: "Halaqa",
                        principalColumn: "HalaqaID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Path_Halaqa_Relationship_MemorizationPath_MemorizationPathPathId",
                        column: x => x.MemorizationPathPathId,
                        principalTable: "MemorizationPath",
                        principalColumn: "PathID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    StudentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrentEducationalLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EducationalQualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HalaqaID = table.Column<int>(type: "int", nullable: false),
                    ParentID = table.Column<int>(type: "int", nullable: true),
                    BeginOfMemorize = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    MemorizationQuorum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CurrentMemorizedJuz = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.StudentID);
                    table.ForeignKey(
                        name: "FK_Student_Person",
                        column: x => x.PersonId,
                        principalTable: "People",
                        principalColumn: "PersonId");
                    table.ForeignKey(
                        name: "FK__Student__HalaqaI__73BA3083",
                        column: x => x.HalaqaID,
                        principalTable: "Halaqa",
                        principalColumn: "HalaqaID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__Student__ParentI__74AE54BC",
                        column: x => x.ParentID,
                        principalTable: "Parents",
                        principalColumn: "ParentID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DailyMemorization",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Surah = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromPage = table.Column<int>(type: "int", nullable: true),
                    ToPage = table.Column<int>(type: "int", nullable: true),
                    StudentGrade = table.Column<int>(type: "int", nullable: false),
                    Appreciation = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMemorizePlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyMemorization_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyReview",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Surah = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FromNumber = table.Column<int>(type: "int", nullable: false),
                    ToNumber = table.Column<int>(type: "int", nullable: false),
                    StudentGrade = table.Column<int>(type: "int", nullable: false),
                    Appreciation = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DailyRev__3214EC07D9BD83CA", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyReview_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Manhaj",
                columns: table => new
                {
                    ManhajID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Picture = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NumberOfLessons = table.Column<int>(type: "int", nullable: false),
                    PdfFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetAudionce = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Goals = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manhaj", x => x.ManhajID);
                    table.ForeignKey(
                        name: "FK_Manhaj_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID");
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendance",
                columns: table => new
                {
                    StudentAttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    HalaqaId = table.Column<int>(type: "int", nullable: false),
                    date = table.Column<DateOnly>(type: "date", nullable: false),
                    AttendanceStatus = table.Column<int>(type: "int", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAttendance", x => x.StudentAttendanceId);
                    table.ForeignKey(
                        name: "FK_StudentAttendance_Halaqa_HalaqaId",
                        column: x => x.HalaqaId,
                        principalTable: "Halaqa",
                        principalColumn: "HalaqaID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentAttendance_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DailyMemorizationMistakes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyMemorizationID = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeID = table.Column<int>(type: "int", nullable: false),
                    MistakeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMemorizationMistakes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DailyMemorizationMistakes_DailyMemorization_DailyMemorizationID",
                        column: x => x.DailyMemorizationID,
                        principalTable: "DailyMemorization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyMemorizationMistakes_MistakeType_MistakeTypeID",
                        column: x => x.MistakeTypeID,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DailyReviewMistakes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DailyReviewID = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeID = table.Column<int>(type: "int", nullable: false),
                    MistakeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyReviewMistakes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_DailyReviewMistakes_DailyReview_DailyReviewID",
                        column: x => x.DailyReviewID,
                        principalTable: "DailyReview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DailyReviewMistakes_MistakeType_MistakeTypeID",
                        column: x => x.MistakeTypeID,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Exam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    ManhajID = table.Column<int>(type: "int", nullable: false),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExamTypeId = table.Column<int>(type: "int", nullable: false),
                    StudentGrade = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StudentAppreciation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentID1 = table.Column<int>(type: "int", nullable: true)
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
                        name: "FK_Exam_Manhaj_ManhajID",
                        column: x => x.ManhajID,
                        principalTable: "Manhaj",
                        principalColumn: "ManhajID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exam_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exam_Student_StudentID1",
                        column: x => x.StudentID1,
                        principalTable: "Student",
                        principalColumn: "StudentID");
                });

            migrationBuilder.CreateTable(
                name: "HalaqaManhaj",
                columns: table => new
                {
                    HalaqaManhajID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HalaqaID = table.Column<int>(type: "int", nullable: true),
                    ManhajID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HalaqaManhaj", x => x.HalaqaManhajID);
                    table.ForeignKey(
                        name: "FK_HalaqaManhaj_Halaqa_HalaqaID",
                        column: x => x.HalaqaID,
                        principalTable: "Halaqa",
                        principalColumn: "HalaqaID");
                    table.ForeignKey(
                        name: "FK_HalaqaManhaj_Manhaj_ManhajID",
                        column: x => x.ManhajID,
                        principalTable: "Manhaj",
                        principalColumn: "ManhajID");
                });

            migrationBuilder.CreateTable(
                name: "ExamMistakes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamID = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeID = table.Column<int>(type: "int", nullable: false),
                    MistakeCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamMistakes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ExamMistakes_Exam_ExamID",
                        column: x => x.ExamID,
                        principalTable: "Exam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamMistakes_MistakeType_MistakeTypeID",
                        column: x => x.MistakeTypeID,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AcademicYear",
                columns: new[] { "AcademicYearID", "AcademicYear", "DateOfBeginYear", "DateOfEndYear", "IsActive", "StudentRegistrationSuspensionDate" },
                values: new object[,]
                {
                    { 1, "1440/1441", new DateOnly(2019, 9, 1), new DateOnly(2020, 6, 30), false, new DateOnly(2019, 12, 15) },
                    { 2, "1441/1442", new DateOnly(2020, 9, 1), new DateOnly(2021, 6, 30), false, new DateOnly(2020, 12, 15) },
                    { 3, "1442/1443", new DateOnly(2021, 9, 1), new DateOnly(2022, 6, 30), false, new DateOnly(2021, 12, 15) },
                    { 4, "1443/1444", new DateOnly(2022, 9, 1), new DateOnly(2023, 6, 30), false, new DateOnly(2022, 12, 15) },
                    { 5, "1444/1445", new DateOnly(2023, 9, 1), new DateOnly(2024, 6, 30), true, new DateOnly(2023, 12, 15) },
                    { 6, "1445/1446", new DateOnly(2024, 9, 1), new DateOnly(2025, 6, 30), false, new DateOnly(2024, 12, 15) },
                    { 7, "1446/1447", new DateOnly(2025, 9, 1), new DateOnly(2026, 6, 30), false, new DateOnly(2025, 12, 15) },
                    { 8, "1447/1448", new DateOnly(2026, 9, 1), new DateOnly(2027, 6, 30), false, new DateOnly(2026, 12, 15) },
                    { 9, "1448/1449", new DateOnly(2027, 9, 1), new DateOnly(2028, 6, 30), false, new DateOnly(2027, 12, 15) },
                    { 10, "1449/1450", new DateOnly(2028, 9, 1), new DateOnly(2029, 6, 30), false, new DateOnly(2028, 12, 15) },
                    { 11, "1450/1451", new DateOnly(2029, 9, 1), new DateOnly(2030, 6, 30), false, new DateOnly(2029, 12, 15) },
                    { 12, "1451/1452", new DateOnly(2030, 9, 1), new DateOnly(2031, 6, 30), false, new DateOnly(2030, 12, 15) },
                    { 13, "1452/1453", new DateOnly(2031, 9, 1), new DateOnly(2032, 6, 30), false, new DateOnly(2031, 12, 15) },
                    { 14, "1453/1454", new DateOnly(2032, 9, 1), new DateOnly(2033, 6, 30), false, new DateOnly(2032, 12, 15) },
                    { 15, "1454/1455", new DateOnly(2033, 9, 1), new DateOnly(2034, 6, 30), false, new DateOnly(2033, 12, 15) },
                    { 16, "1455/1456", new DateOnly(2034, 9, 1), new DateOnly(2035, 6, 30), false, new DateOnly(2034, 12, 15) },
                    { 17, "1456/1457", new DateOnly(2035, 9, 1), new DateOnly(2036, 6, 30), false, new DateOnly(2035, 12, 15) },
                    { 18, "1457/1458", new DateOnly(2036, 9, 1), new DateOnly(2037, 6, 30), false, new DateOnly(2036, 12, 15) },
                    { 19, "1458/1459", new DateOnly(2037, 9, 1), new DateOnly(2038, 6, 30), false, new DateOnly(2037, 12, 15) },
                    { 20, "1459/1460", new DateOnly(2038, 9, 1), new DateOnly(2039, 6, 30), false, new DateOnly(2038, 12, 15) }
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
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "11111111-1111-1111-1111-111111111111", null, "أداري", "أداري" },
                    { "22222222-2222-2222-2222-222222222222", null, "معلم", "معلم" }
                });

            migrationBuilder.InsertData(
                table: "Manhaj",
                columns: new[] { "ManhajID", "AuthorName", "Goals", "Name", "NumberOfLessons", "PdfFilePath", "Picture", "StudentID", "TargetAudionce" },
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
                columns: new[] { "PathID", "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[,]
                {
                    { 1, "الناس", "الذاريات", "المستوى الأول" },
                    { 2, "ق", "الشعراء", "المستوى الثاني" },
                    { 3, "الفرقان", "الرعد", "المستوى الثالث" },
                    { 4, "يوسف", "الأنعام", "المستوى الرابع" },
                    { 5, "المائدة", "الفاتحة", "المستوى الخامس" }
                });

            migrationBuilder.InsertData(
                table: "Parents",
                columns: new[] { "ParentID", "Name", "PhoneNumber", "WhatsUpNumber" },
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
                columns: new[] { "PersonId", "Address", "BirthDate", "FullName", "PhoneNumber" },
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
                table: "ActivitiesImages",
                columns: new[] { "ActivityImageID", "ActivityId", "ImageURL" },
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
                table: "Teacher",
                columns: new[] { "TeacherID", "AmountOfMemorization", "Courses", "Education", "Experience", "IsMojaz", "JobTitle", "MaritalStatus", "MemorizationLevel", "NationalId", "PassportNumber", "PersonID", "UserId" },
                values: new object[,]
                {
                    { 1, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000001", "P100001", 1, null },
                    { 2, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000002", "P100002", 2, null },
                    { 3, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000003", "P100003", 3, null },
                    { 4, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000004", "P100004", 4, null },
                    { 5, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000005", "P100005", 5, null },
                    { 6, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000006", "P100006", 6, null },
                    { 7, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000007", "P100007", 7, null },
                    { 8, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000008", "P100008", 8, null },
                    { 9, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000009", "P100009", 9, null },
                    { 10, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000010", "P100010", 10, null },
                    { 11, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000011", "P100011", 11, null },
                    { 12, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000012", "P100012", 12, null },
                    { 13, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000013", "P100013", 13, null },
                    { 14, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000014", "P100014", 14, null },
                    { 15, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000015", "P100015", 15, null },
                    { 16, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000016", "P100016", 16, null },
                    { 17, "جزء عم", "التجويد", "بكالوريوس", "5 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000017", "P100017", 17, null },
                    { 18, "جزء تبارك", "الحفظ", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000018", "P100018", 18, null },
                    { 19, "جزء عم", "التجويد", "بكالوريوس", "6 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000019", "P100019", 19, null },
                    { 20, "جزء عم", "الحفظ", "دبلوم", "3 سنوات", false, "معلم قرآن", "متزوج", "متوسط", "100000020", "P100020", 20, null },
                    { 21, "جزء تبارك", "التجويد", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متقدم", "100000100", "P100100", 100, null },
                    { 22, "جزء تبارك", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000022", "P100022", 22, null },
                    { 23, "خمسة أجزاء", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000023", "P100023", 23, null },
                    { 24, "عشرة أجزاء", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000024", "P100024", 24, null },
                    { 25, "خمسة عشر جزءًا", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000025", "P100025", 25, null },
                    { 26, "عشرون جزءًا", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000026", "P100026", 26, null },
                    { 27, "ثلاثون جزءًا", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000027", "P100027", 27, null },
                    { 28, "جزء عم", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000028", "P100028", 28, null },
                    { 29, "جزء تبارك", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000029", "P100029", 29, null },
                    { 30, "خمسة أجزاء", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000030", "P100030", 30, null },
                    { 31, "عشرة أجزاء", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000031", "P100031", 31, null },
                    { 32, "خمسة عشر جزءًا", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000032", "P100032", 32, null },
                    { 33, "عشرون جزءًا", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000033", "P100033", 33, null },
                    { 34, "ثلاثون جزءًا", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000034", "P100034", 34, null },
                    { 35, "جزء عم", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000035", "P100035", 35, null },
                    { 36, "جزء تبارك", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000036", "P100036", 36, null },
                    { 37, "خمسة أجزاء", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000037", "P100037", 37, null },
                    { 38, "عشرة أجزاء", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000038", "P100038", 38, null },
                    { 39, "خمسة عشر جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000039", "P100039", 39, null },
                    { 40, "عشرون جزءًا", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000040", "P100040", 40, null },
                    { 41, "ثلاثون جزءًا", "الحفظ", "ماجستير", "12 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000041", "P100041", 41, null },
                    { 42, "جزء عم", "النحو", "بكالوريوس", "13 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000042", "P100042", 42, null },
                    { 43, "جزء تبارك", "القراءات", "دبلوم", "14 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000043", "P100043", 43, null },
                    { 44, "خمسة أجزاء", "الأداء القرآني", "ماجستير", "15 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000044", "P100044", 44, null },
                    { 45, "عشرة أجزاء", "التجويد", "بكالوريوس", "1 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000045", "P100045", 45, null },
                    { 46, "خمسة عشر جزءًا", "الحفظ", "دبلوم", "2 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000046", "P100046", 46, null },
                    { 47, "عشرون جزءًا", "النحو", "ماجستير", "3 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000047", "P100047", 47, null },
                    { 48, "ثلاثون جزءًا", "القراءات", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000048", "P100048", 48, null },
                    { 49, "جزء عم", "الأداء القرآني", "دبلوم", "5 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000049", "P100049", 49, null },
                    { 50, "جزء تبارك", "التجويد", "ماجستير", "6 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000050", "P100050", 50, null },
                    { 51, "خمسة أجزاء", "الحفظ", "بكالوريوس", "7 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000051", "P100051", 51, null },
                    { 52, "عشرة أجزاء", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000052", "P100052", 52, null },
                    { 53, "خمسة عشر جزءًا", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000053", "P100053", 53, null },
                    { 54, "عشرون جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000054", "P100054", 54, null },
                    { 55, "ثلاثون جزءًا", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000055", "P100055", 55, null },
                    { 56, "جزء عم", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000056", "P100056", 56, null },
                    { 57, "جزء تبارك", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000057", "P100057", 57, null },
                    { 58, "خمسة أجزاء", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000058", "P100058", 58, null },
                    { 59, "عشرة أجزاء", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000059", "P100059", 59, null },
                    { 60, "خمسة عشر جزءًا", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000060", "P100060", 60, null },
                    { 61, "عشرون جزءًا", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000061", "P100061", 61, null },
                    { 62, "ثلاثون جزءًا", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000062", "P100062", 62, null },
                    { 63, "جزء عم", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000063", "P100063", 63, null },
                    { 64, "جزء تبارك", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000064", "P100064", 64, null },
                    { 65, "خمسة أجزاء", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000065", "P100065", 65, null },
                    { 66, "عشرة أجزاء", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000066", "P100066", 66, null },
                    { 67, "خمسة عشر جزءًا", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000067", "P100067", 67, null },
                    { 68, "عشرون جزءًا", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000068", "P100068", 68, null },
                    { 69, "ثلاثون جزءًا", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000069", "P100069", 69, null },
                    { 70, "جزء عم", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000070", "P100070", 70, null },
                    { 71, "جزء تبارك", "الحفظ", "ماجستير", "12 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000071", "P100071", 71, null },
                    { 72, "خمسة أجزاء", "النحو", "بكالوريوس", "13 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000072", "P100072", 72, null },
                    { 73, "عشرة أجزاء", "القراءات", "دبلوم", "14 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000073", "P100073", 73, null },
                    { 74, "خمسة عشر جزءًا", "الأداء القرآني", "ماجستير", "15 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000074", "P100074", 74, null },
                    { 75, "عشرون جزءًا", "التجويد", "بكالوريوس", "1 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000075", "P100075", 75, null },
                    { 76, "ثلاثون جزءًا", "الحفظ", "دبلوم", "2 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000076", "P100076", 76, null },
                    { 77, "جزء عم", "النحو", "ماجستير", "3 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000077", "P100077", 77, null },
                    { 78, "جزء تبارك", "القراءات", "بكالوريوس", "4 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000078", "P100078", 78, null },
                    { 79, "خمسة أجزاء", "الأداء القرآني", "دبلوم", "5 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000079", "P100079", 79, null },
                    { 80, "عشرة أجزاء", "التجويد", "ماجستير", "6 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000080", "P100080", 80, null },
                    { 81, "خمسة عشر جزءًا", "الحفظ", "بكالوريوس", "7 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000081", "P100081", 81, null },
                    { 82, "عشرون جزءًا", "النحو", "دبلوم", "8 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000082", "P100082", 82, null },
                    { 83, "ثلاثون جزءًا", "القراءات", "ماجستير", "9 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000083", "P100083", 83, null },
                    { 84, "جزء عم", "الأداء القرآني", "بكالوريوس", "10 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000084", "P100084", 84, null },
                    { 85, "جزء تبارك", "التجويد", "دبلوم", "11 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000085", "P100085", 85, null },
                    { 86, "خمسة أجزاء", "الحفظ", "ماجستير", "12 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000086", "P100086", 86, null },
                    { 87, "عشرة أجزاء", "النحو", "بكالوريوس", "13 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000087", "P100087", 87, null },
                    { 88, "خمسة عشر جزءًا", "القراءات", "دبلوم", "14 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000088", "P100088", 88, null },
                    { 89, "عشرون جزءًا", "الأداء القرآني", "ماجستير", "15 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000089", "P100089", 89, null },
                    { 90, "ثلاثون جزءًا", "التجويد", "بكالوريوس", "1 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000090", "P100090", 90, null },
                    { 91, "جزء عم", "الحفظ", "دبلوم", "2 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000091", "P100091", 91, null },
                    { 92, "جزء تبارك", "النحو", "ماجستير", "3 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000092", "P100092", 92, null },
                    { 93, "خمسة أجزاء", "القراءات", "بكالوريوس", "4 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000093", "P100093", 93, null },
                    { 94, "عشرة أجزاء", "الأداء القرآني", "دبلوم", "5 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "100000094", "P100094", 94, null },
                    { 95, "خمسة عشر جزءًا", "التجويد", "ماجستير", "6 سنوات", false, "معلم قرآن", "مطلق", "عالي", "100000095", "P100095", 95, null },
                    { 96, "عشرون جزءًا", "الحفظ", "بكالوريوس", "7 سنوات", true, "معلم قرآن", "أعزب", "متوسط", "100000096", "P100096", 96, null },
                    { 97, "ثلاثون جزءًا", "النحو", "دبلوم", "8 سنوات", false, "معلم قرآن", "متزوج", "متقدم", "100000097", "P100097", 97, null },
                    { 98, "جزء عم", "القراءات", "ماجستير", "9 سنوات", true, "معلم قرآن", "مطلق", "عالي", "100000098", "P100098", 98, null },
                    { 99, "جزء تبارك", "الأداء القرآني", "بكالوريوس", "10 سنوات", false, "معلم قرآن", "أعزب", "متوسط", "100000099", "P100099", 99, null },
                    { 100, "خمسة أجزاء", "التجويد", "دبلوم", "11 سنوات", true, "معلم قرآن", "متزوج", "متقدم", "1000000100", "P1000100", 100, null }
                });

            migrationBuilder.InsertData(
                table: "Halaqa",
                columns: new[] { "HalaqaID", "AcademicYearID", "Capacity", "Name", "Period", "TeacherID" },
                values: new object[,]
                {
                    { 1, 1, 0, "حلقة النور", "صباحي", 1 },
                    { 2, 2, 0, "حلقة الفرقان", "مسائي", 2 },
                    { 3, 3, 0, "حلقة الإيمان", "صباحي", 3 },
                    { 4, 4, 0, "حلقة الهدى", "مسائي", 4 },
                    { 5, 5, 0, "حلقة الفلاح", "صباحي", 5 },
                    { 6, 7, 0, "حلقة التقوى", "مسائي", 6 },
                    { 7, 8, 0, "حلقة البر", "صباحي", 7 },
                    { 8, 1, 0, "حلقة الإحسان", "مسائي", 8 },
                    { 9, 1, 0, "حلقة الصديق", "صباحي", 9 },
                    { 10, 1, 0, "حلقة الفاروق", "مسائي", 10 }
                });

            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "StudentID", "BeginOfMemorize", "CreatedAt", "CurrentEducationalLevel", "CurrentMemorizedJuz", "EducationalQualification", "HalaqaID", "MemorizationQuorum", "ParentID", "PersonId" },
                values: new object[,]
                {
                    { 1, "سورة الفاتحة", new DateTime(2025, 11, 2, 8, 27, 4, 672, DateTimeKind.Local).AddTicks(6288), "الابتدائية", 2, "صف 2", 1, "11 آية", 1, 1 },
                    { 2, "سورة البقرة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(333), "الابتدائية", 3, "صف 3", 2, "12 آية", 2, 2 },
                    { 3, "سورة آل عمران", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(371), "الابتدائية", 4, "صف 4", 3, "13 آية", 3, 3 },
                    { 4, "سورة النساء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(421), "الابتدائية", 5, "صف 5", 4, "14 آية", 4, 4 },
                    { 5, "سورة المائدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(426), "الابتدائية", 1, "صف 6", 5, "15 آية", 5, 5 },
                    { 6, "سورة الأنعام", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(429), "الابتدائية", 2, "صف 1", 6, "16 آية", 6, 6 },
                    { 7, "سورة الأعراف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(433), "الابتدائية", 3, "صف 2", 7, "17 آية", 7, 7 },
                    { 8, "سورة الأنفال", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(437), "الابتدائية", 4, "صف 3", 8, "18 آية", 8, 8 },
                    { 9, "سورة التوبة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(441), "الابتدائية", 5, "صف 4", 9, "19 آية", 9, 9 },
                    { 10, "سورة يونس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(445), "الابتدائية", 1, "صف 5", 10, "20 آية", 10, 10 },
                    { 11, "سورة هود", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(449), "الابتدائية", 2, "صف 6", 1, "21 آية", 11, 11 },
                    { 12, "سورة يوسف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(454), "الابتدائية", 3, "صف 1", 2, "22 آية", 12, 12 },
                    { 13, "سورة الرعد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(465), "الابتدائية", 4, "صف 2", 3, "23 آية", 13, 13 },
                    { 14, "سورة إبراهيم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(469), "الابتدائية", 5, "صف 3", 4, "24 آية", 14, 14 },
                    { 15, "سورة الحجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(494), "الابتدائية", 1, "صف 4", 5, "25 آية", 15, 15 },
                    { 16, "سورة النحل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(499), "الابتدائية", 2, "صف 5", 6, "26 آية", 16, 16 },
                    { 17, "سورة الإسراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(503), "الابتدائية", 3, "صف 6", 7, "27 آية", 17, 17 },
                    { 18, "سورة الكهف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(506), "الابتدائية", 4, "صف 1", 8, "28 آية", 18, 18 },
                    { 19, "سورة مريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(510), "الابتدائية", 5, "صف 2", 9, "29 آية", 19, 19 },
                    { 20, "سورة طه", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(514), "الابتدائية", 1, "صف 3", 10, "10 آية", 20, 20 },
                    { 21, "سورة الأنبياء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(519), "الابتدائية", 2, "صف 4", 1, "11 آية", 21, 21 },
                    { 22, "سورة الحج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(522), "الابتدائية", 3, "صف 5", 2, "12 آية", 22, 22 },
                    { 23, "سورة المؤمنون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(527), "الابتدائية", 4, "صف 6", 3, "13 آية", 23, 23 },
                    { 24, "سورة النور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(530), "الابتدائية", 5, "صف 1", 4, "14 آية", 24, 24 },
                    { 25, "سورة الفرقان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(534), "الابتدائية", 1, "صف 2", 5, "15 آية", 25, 25 },
                    { 26, "سورة الشعراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(582), "الابتدائية", 2, "صف 3", 6, "16 آية", 26, 26 },
                    { 27, "سورة النمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(587), "الابتدائية", 3, "صف 4", 7, "17 آية", 27, 27 },
                    { 28, "سورة القصص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(592), "الابتدائية", 4, "صف 5", 8, "18 آية", 28, 28 },
                    { 29, "سورة العنكبوت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(596), "الابتدائية", 5, "صف 6", 9, "19 آية", 29, 29 },
                    { 30, "سورة الروم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(600), "الابتدائية", 1, "صف 1", 10, "20 آية", 30, 30 },
                    { 31, "سورة لقمان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(603), "الابتدائية", 2, "صف 2", 1, "21 آية", 31, 31 },
                    { 32, "سورة السجدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(607), "الابتدائية", 3, "صف 3", 2, "22 آية", 32, 32 },
                    { 33, "سورة الأحزاب", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(611), "الابتدائية", 4, "صف 4", 3, "23 آية", 33, 33 },
                    { 34, "سورة سبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(615), "الابتدائية", 5, "صف 5", 4, "24 آية", 34, 34 },
                    { 35, "سورة فاطر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(622), "الابتدائية", 1, "صف 6", 5, "25 آية", 35, 35 },
                    { 36, "سورة يس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(625), "الابتدائية", 2, "صف 1", 6, "26 آية", 36, 36 },
                    { 37, "سورة الصافات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(629), "الابتدائية", 3, "صف 2", 7, "27 آية", 37, 37 },
                    { 38, "سورة ص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(651), "الابتدائية", 4, "صف 3", 8, "28 آية", 38, 38 },
                    { 39, "سورة الزمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(655), "الابتدائية", 5, "صف 4", 9, "29 آية", 39, 39 },
                    { 40, "سورة غافر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(659), "الابتدائية", 1, "صف 5", 10, "10 آية", 40, 40 },
                    { 41, "سورة فصلت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(663), "الابتدائية", 2, "صف 6", 1, "11 آية", 41, 41 },
                    { 42, "سورة الشورى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(667), "الابتدائية", 3, "صف 1", 2, "12 آية", 42, 42 },
                    { 43, "سورة الزخرف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(670), "الابتدائية", 4, "صف 2", 3, "13 آية", 43, 43 },
                    { 44, "سورة الدخان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(674), "الابتدائية", 5, "صف 3", 4, "14 آية", 44, 44 },
                    { 45, "سورة الجاثية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(678), "الابتدائية", 1, "صف 4", 5, "15 آية", 45, 45 },
                    { 46, "سورة الأحقاف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(682), "الابتدائية", 2, "صف 5", 6, "16 آية", 46, 46 },
                    { 47, "سورة محمد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(685), "الابتدائية", 3, "صف 6", 7, "17 آية", 47, 47 },
                    { 48, "سورة الفتح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(689), "الابتدائية", 4, "صف 1", 8, "18 آية", 48, 48 },
                    { 49, "سورة الحجرات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(711), "الابتدائية", 5, "صف 2", 9, "19 آية", 49, 49 },
                    { 50, "سورة ق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(715), "الابتدائية", 1, "صف 3", 10, "20 آية", 50, 50 },
                    { 51, "سورة الذاريات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(719), "الابتدائية", 2, "صف 4", 1, "21 آية", 51, 51 },
                    { 52, "سورة الطور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(723), "الابتدائية", 3, "صف 5", 2, "22 آية", 52, 52 },
                    { 53, "سورة النجم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(727), "الابتدائية", 4, "صف 6", 3, "23 آية", 53, 53 },
                    { 54, "سورة القمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(730), "الابتدائية", 5, "صف 1", 4, "24 آية", 54, 54 },
                    { 55, "سورة الرحمن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(734), "الابتدائية", 1, "صف 2", 5, "25 آية", 55, 55 },
                    { 56, "سورة الواقعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(738), "الابتدائية", 2, "صف 3", 6, "26 آية", 56, 56 },
                    { 57, "سورة الحديد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(742), "الابتدائية", 3, "صف 4", 7, "27 آية", 57, 57 },
                    { 58, "سورة المجادلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(746), "الابتدائية", 4, "صف 5", 8, "28 آية", 58, 58 },
                    { 59, "سورة الحشر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(749), "الابتدائية", 5, "صف 6", 9, "29 آية", 59, 59 },
                    { 60, "سورة الممتحنة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(779), "الابتدائية", 1, "صف 1", 10, "10 آية", 60, 60 },
                    { 61, "سورة الصف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(783), "الابتدائية", 2, "صف 2", 1, "11 آية", 61, 61 },
                    { 62, "سورة الجمعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(787), "الابتدائية", 3, "صف 3", 2, "12 آية", 62, 62 },
                    { 63, "سورة المنافقون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(791), "الابتدائية", 4, "صف 4", 3, "13 آية", 63, 63 },
                    { 64, "سورة التغابن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(794), "الابتدائية", 5, "صف 5", 4, "14 آية", 64, 64 },
                    { 65, "سورة الطلاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(798), "الابتدائية", 1, "صف 6", 5, "15 آية", 65, 65 },
                    { 66, "سورة التحريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(802), "الابتدائية", 2, "صف 1", 6, "16 آية", 66, 66 },
                    { 67, "سورة الملك", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(806), "الابتدائية", 3, "صف 2", 7, "17 آية", 67, 67 },
                    { 68, "سورة القلم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(809), "الابتدائية", 4, "صف 3", 8, "18 آية", 68, 68 },
                    { 69, "سورة الحاقة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(813), "الابتدائية", 5, "صف 4", 9, "19 آية", 69, 69 },
                    { 70, "سورة المعارج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(817), "الابتدائية", 1, "صف 5", 10, "20 آية", 70, 70 },
                    { 71, "سورة نوح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(838), "الابتدائية", 2, "صف 6", 1, "21 آية", 71, 71 },
                    { 72, "سورة الجن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(842), "الابتدائية", 3, "صف 1", 2, "22 آية", 72, 72 },
                    { 73, "سورة المزمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(846), "الابتدائية", 4, "صف 2", 3, "23 آية", 73, 73 },
                    { 74, "سورة المدثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(850), "الابتدائية", 5, "صف 3", 4, "24 آية", 74, 74 },
                    { 75, "سورة القيامة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(857), "الابتدائية", 1, "صف 4", 5, "25 آية", 75, 75 },
                    { 76, "سورة الإنسان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(861), "الابتدائية", 2, "صف 5", 6, "26 آية", 76, 76 },
                    { 77, "سورة المرسلات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(865), "الابتدائية", 3, "صف 6", 7, "27 آية", 77, 77 },
                    { 78, "سورة النبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(869), "الابتدائية", 4, "صف 1", 8, "28 آية", 78, 78 },
                    { 79, "سورة النازعات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(872), "الابتدائية", 5, "صف 2", 9, "29 آية", 79, 79 },
                    { 80, "سورة عبس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(884), "الابتدائية", 1, "صف 3", 10, "10 آية", 80, 80 },
                    { 81, "سورة التكوير", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(888), "الابتدائية", 2, "صف 4", 1, "11 آية", 81, 81 },
                    { 82, "سورة الانفطار", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(910), "الابتدائية", 3, "صف 5", 2, "12 آية", 82, 82 },
                    { 83, "سورة المطففين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(914), "الابتدائية", 4, "صف 6", 3, "13 آية", 83, 83 },
                    { 84, "سورة الانشقاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(918), "الابتدائية", 5, "صف 1", 4, "14 آية", 84, 84 },
                    { 85, "سورة البروج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(921), "الابتدائية", 1, "صف 2", 5, "15 آية", 85, 85 },
                    { 86, "سورة الطارق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(925), "الابتدائية", 2, "صف 3", 6, "16 آية", 86, 86 },
                    { 87, "سورة الأعلى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(929), "الابتدائية", 3, "صف 4", 7, "17 آية", 87, 87 },
                    { 88, "سورة الغاشية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(935), "الابتدائية", 4, "صف 5", 8, "18 آية", 88, 88 },
                    { 89, "سورة الفجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(939), "الابتدائية", 5, "صف 6", 9, "19 آية", 89, 89 },
                    { 90, "سورة البلد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(943), "الابتدائية", 1, "صف 1", 10, "20 آية", 90, 90 },
                    { 91, "سورة الشمس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(947), "الابتدائية", 2, "صف 2", 1, "21 آية", 91, 91 },
                    { 92, "سورة الليل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(950), "الابتدائية", 3, "صف 3", 2, "22 آية", 92, 92 },
                    { 93, "سورة الضحى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(972), "الابتدائية", 4, "صف 4", 3, "23 آية", 93, 93 },
                    { 94, "سورة الشرح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(976), "الابتدائية", 5, "صف 5", 4, "24 آية", 94, 94 },
                    { 95, "سورة التين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(980), "الابتدائية", 1, "صف 6", 5, "25 آية", 95, 95 },
                    { 96, "سورة العلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(983), "الابتدائية", 2, "صف 1", 6, "26 آية", 96, 96 },
                    { 97, "سورة القدر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(987), "الابتدائية", 3, "صف 2", 7, "27 آية", 97, 97 },
                    { 98, "سورة البينة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(991), "الابتدائية", 4, "صف 3", 8, "28 آية", 98, 98 },
                    { 99, "سورة الزلزلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(995), "الابتدائية", 5, "صف 4", 9, "29 آية", 99, 99 },
                    { 100, "سورة العاديات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(998), "الابتدائية", 1, "صف 5", 10, "10 آية", 100, 100 },
                    { 101, "سورة القارعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1002), "الابتدائية", 2, "صف 6", 1, "11 آية", 1, 1 },
                    { 102, "سورة التكاثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1006), "الابتدائية", 3, "صف 1", 2, "12 آية", 2, 2 },
                    { 103, "سورة العصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1013), "الابتدائية", 4, "صف 2", 3, "13 آية", 3, 3 },
                    { 104, "سورة الهمزة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1035), "الابتدائية", 5, "صف 3", 4, "14 آية", 4, 4 },
                    { 105, "سورة الفيل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1039), "الابتدائية", 1, "صف 4", 5, "15 آية", 5, 5 },
                    { 106, "سورة قريش", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1044), "الابتدائية", 2, "صف 5", 6, "16 آية", 6, 6 },
                    { 107, "سورة الماعون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1048), "الابتدائية", 3, "صف 6", 7, "17 آية", 7, 7 },
                    { 108, "سورة الكوثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1052), "الابتدائية", 4, "صف 1", 8, "18 آية", 8, 8 },
                    { 109, "سورة الكافرون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1056), "الابتدائية", 5, "صف 2", 9, "19 آية", 9, 9 },
                    { 110, "سورة النصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1060), "الابتدائية", 1, "صف 3", 10, "20 آية", 10, 10 },
                    { 111, "سورة المسد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1064), "الابتدائية", 2, "صف 4", 1, "21 آية", 11, 11 },
                    { 112, "سورة الإخلاص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1067), "الابتدائية", 3, "صف 5", 2, "22 آية", 12, 12 },
                    { 113, "سورة الفلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1071), "الابتدائية", 4, "صف 6", 3, "23 آية", 13, 13 },
                    { 114, "سورة الناس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1075), "الابتدائية", 5, "صف 1", 4, "24 آية", 14, 14 },
                    { 115, "سورة الفاتحة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1100), "الابتدائية", 1, "صف 2", 5, "25 آية", 15, 15 },
                    { 116, "سورة البقرة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1104), "الابتدائية", 2, "صف 3", 6, "26 آية", 16, 16 },
                    { 117, "سورة آل عمران", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1108), "الابتدائية", 3, "صف 4", 7, "27 آية", 17, 17 },
                    { 118, "سورة النساء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1112), "الابتدائية", 4, "صف 5", 8, "28 آية", 18, 18 },
                    { 119, "سورة المائدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1116), "الابتدائية", 5, "صف 6", 9, "29 آية", 19, 19 },
                    { 120, "سورة الأنعام", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1119), "الابتدائية", 1, "صف 1", 10, "10 آية", 20, 20 },
                    { 121, "سورة الأعراف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1123), "الابتدائية", 2, "صف 2", 1, "11 آية", 21, 21 },
                    { 122, "سورة الأنفال", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1127), "الابتدائية", 3, "صف 3", 2, "12 آية", 22, 22 },
                    { 123, "سورة التوبة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1131), "الابتدائية", 4, "صف 4", 3, "13 آية", 23, 23 },
                    { 124, "سورة يونس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1134), "الابتدائية", 5, "صف 5", 4, "14 آية", 24, 24 },
                    { 125, "سورة هود", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1138), "الابتدائية", 1, "صف 6", 5, "15 آية", 25, 25 },
                    { 126, "سورة يوسف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1161), "الابتدائية", 2, "صف 1", 6, "16 آية", 26, 26 },
                    { 127, "سورة الرعد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1164), "الابتدائية", 3, "صف 2", 7, "17 آية", 27, 27 },
                    { 128, "سورة إبراهيم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1168), "الابتدائية", 4, "صف 3", 8, "18 آية", 28, 28 },
                    { 129, "سورة الحجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1172), "الابتدائية", 5, "صف 4", 9, "19 آية", 29, 29 },
                    { 130, "سورة النحل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1176), "الابتدائية", 1, "صف 5", 10, "20 آية", 30, 30 },
                    { 131, "سورة الإسراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1180), "الابتدائية", 2, "صف 6", 1, "21 آية", 31, 31 },
                    { 132, "سورة الكهف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1183), "الابتدائية", 3, "صف 1", 2, "22 آية", 32, 32 },
                    { 133, "سورة مريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1187), "الابتدائية", 4, "صف 2", 3, "23 آية", 33, 33 },
                    { 134, "سورة طه", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1199), "الابتدائية", 5, "صف 3", 4, "24 آية", 34, 34 },
                    { 135, "سورة الأنبياء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1202), "الابتدائية", 1, "صف 4", 5, "25 آية", 35, 35 },
                    { 136, "سورة الحج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1206), "الابتدائية", 2, "صف 5", 6, "26 آية", 36, 36 },
                    { 137, "سورة المؤمنون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1228), "الابتدائية", 3, "صف 6", 7, "27 آية", 37, 37 },
                    { 138, "سورة النور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1232), "الابتدائية", 4, "صف 1", 8, "28 آية", 38, 38 },
                    { 139, "سورة الفرقان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1236), "الابتدائية", 5, "صف 2", 9, "29 آية", 39, 39 },
                    { 140, "سورة الشعراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1239), "الابتدائية", 1, "صف 3", 10, "10 آية", 40, 40 },
                    { 141, "سورة النمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1248), "الابتدائية", 2, "صف 4", 1, "11 آية", 41, 41 },
                    { 142, "سورة القصص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1252), "الابتدائية", 3, "صف 5", 2, "12 آية", 42, 42 },
                    { 143, "سورة العنكبوت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1256), "الابتدائية", 4, "صف 6", 3, "13 آية", 43, 43 },
                    { 144, "سورة الروم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1259), "الابتدائية", 5, "صف 1", 4, "14 آية", 44, 44 },
                    { 145, "سورة لقمان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1263), "الابتدائية", 1, "صف 2", 5, "15 آية", 45, 45 },
                    { 146, "سورة السجدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1267), "الابتدائية", 2, "صف 3", 6, "16 آية", 46, 46 },
                    { 147, "سورة الأحزاب", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1271), "الابتدائية", 3, "صف 4", 7, "17 آية", 47, 47 },
                    { 148, "سورة سبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1275), "الابتدائية", 4, "صف 5", 8, "18 آية", 48, 48 },
                    { 149, "سورة فاطر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1297), "الابتدائية", 5, "صف 6", 9, "19 آية", 49, 49 },
                    { 150, "سورة يس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1301), "الابتدائية", 1, "صف 1", 10, "20 آية", 50, 50 },
                    { 151, "سورة الصافات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1306), "الابتدائية", 2, "صف 2", 1, "21 آية", 51, 51 },
                    { 152, "سورة ص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1310), "الابتدائية", 3, "صف 3", 2, "22 آية", 52, 52 },
                    { 153, "سورة الزمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1314), "الابتدائية", 4, "صف 4", 3, "23 آية", 53, 53 },
                    { 154, "سورة غافر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1317), "الابتدائية", 5, "صف 5", 4, "24 آية", 54, 54 },
                    { 155, "سورة فصلت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1321), "الابتدائية", 1, "صف 6", 5, "25 آية", 55, 55 },
                    { 156, "سورة الشورى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1328), "الابتدائية", 2, "صف 1", 6, "26 آية", 56, 56 },
                    { 157, "سورة الزخرف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1332), "الابتدائية", 3, "صف 2", 7, "27 آية", 57, 57 },
                    { 158, "سورة الدخان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1335), "الابتدائية", 4, "صف 3", 8, "28 آية", 58, 58 },
                    { 159, "سورة الجاثية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1339), "الابتدائية", 5, "صف 4", 9, "29 آية", 59, 59 },
                    { 160, "سورة الأحقاف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1361), "الابتدائية", 1, "صف 5", 10, "10 آية", 60, 60 },
                    { 161, "سورة محمد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1365), "الابتدائية", 2, "صف 6", 1, "11 آية", 61, 61 },
                    { 162, "سورة الفتح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1369), "الابتدائية", 3, "صف 1", 2, "12 آية", 62, 62 },
                    { 163, "سورة الحجرات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1373), "الابتدائية", 4, "صف 2", 3, "13 آية", 63, 63 },
                    { 164, "سورة ق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1377), "الابتدائية", 5, "صف 3", 4, "14 آية", 64, 64 },
                    { 165, "سورة الذاريات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1381), "الابتدائية", 1, "صف 4", 5, "15 آية", 65, 65 },
                    { 166, "سورة الطور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1385), "الابتدائية", 2, "صف 5", 6, "16 آية", 66, 66 },
                    { 167, "سورة النجم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1389), "الإعدادية", 3, "صف 6", 7, "17 آية", 67, 67 },
                    { 168, "سورة القمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1392), "الإعدادية", 4, "صف 1", 8, "18 آية", 68, 68 },
                    { 169, "سورة الرحمن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1405), "الإعدادية", 5, "صف 2", 9, "19 آية", 69, 69 },
                    { 170, "سورة الواقعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1409), "الإعدادية", 1, "صف 3", 10, "20 آية", 70, 70 },
                    { 171, "سورة الحديد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1431), "الإعدادية", 2, "صف 4", 1, "21 آية", 71, 71 },
                    { 172, "سورة المجادلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1434), "الإعدادية", 3, "صف 5", 2, "22 آية", 72, 72 },
                    { 173, "سورة الحشر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1438), "الإعدادية", 4, "صف 6", 3, "23 آية", 73, 73 },
                    { 174, "سورة الممتحنة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1442), "الإعدادية", 5, "صف 1", 4, "24 آية", 74, 74 },
                    { 175, "سورة الصف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1446), "الإعدادية", 1, "صف 2", 5, "25 آية", 75, 75 },
                    { 176, "سورة الجمعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1450), "الإعدادية", 2, "صف 3", 6, "26 آية", 76, 76 },
                    { 177, "سورة المنافقون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1453), "الإعدادية", 3, "صف 4", 7, "27 آية", 77, 77 },
                    { 178, "سورة التغابن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1457), "الإعدادية", 4, "صف 5", 8, "28 آية", 78, 78 },
                    { 179, "سورة الطلاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1461), "الإعدادية", 5, "صف 6", 9, "29 آية", 79, 79 },
                    { 180, "سورة التحريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1465), "الإعدادية", 1, "صف 1", 10, "10 آية", 80, 80 },
                    { 181, "سورة الملك", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1468), "الإعدادية", 2, "صف 2", 1, "11 آية", 81, 81 },
                    { 182, "سورة القلم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1492), "الإعدادية", 3, "صف 3", 2, "12 آية", 82, 82 },
                    { 183, "سورة الحاقة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1496), "الإعدادية", 4, "صف 4", 3, "13 آية", 83, 83 },
                    { 184, "سورة المعارج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1500), "الإعدادية", 5, "صف 5", 4, "14 آية", 84, 84 },
                    { 185, "سورة نوح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1504), "الإعدادية", 1, "صف 6", 5, "15 آية", 85, 85 },
                    { 186, "سورة الجن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1507), "الإعدادية", 2, "صف 1", 6, "16 آية", 86, 86 },
                    { 187, "سورة المزمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1511), "الإعدادية", 3, "صف 2", 7, "17 آية", 87, 87 },
                    { 188, "سورة المدثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1522), "الإعدادية", 4, "صف 3", 8, "18 آية", 88, 88 },
                    { 189, "سورة القيامة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1526), "الإعدادية", 5, "صف 4", 9, "19 آية", 89, 89 },
                    { 190, "سورة الإنسان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1530), "الإعدادية", 1, "صف 5", 10, "20 آية", 90, 90 },
                    { 191, "سورة المرسلات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1534), "الإعدادية", 2, "صف 6", 1, "21 آية", 91, 91 },
                    { 192, "سورة النبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1538), "الإعدادية", 3, "صف 1", 2, "22 آية", 92, 92 },
                    { 193, "سورة النازعات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1562), "الإعدادية", 4, "صف 2", 3, "23 آية", 93, 93 },
                    { 194, "سورة عبس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1566), "الإعدادية", 5, "صف 3", 4, "24 آية", 94, 94 },
                    { 195, "سورة التكوير", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1569), "الإعدادية", 1, "صف 4", 5, "25 آية", 95, 95 },
                    { 196, "سورة الانفطار", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1573), "الإعدادية", 2, "صف 5", 6, "26 آية", 96, 96 },
                    { 197, "سورة المطففين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1577), "الإعدادية", 3, "صف 6", 7, "27 آية", 97, 97 },
                    { 198, "سورة الانشقاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1581), "الإعدادية", 4, "صف 1", 8, "28 آية", 98, 98 },
                    { 199, "سورة البروج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1584), "الإعدادية", 5, "صف 2", 9, "29 آية", 99, 99 },
                    { 200, "سورة الطارق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1588), "الإعدادية", 1, "صف 3", 10, "10 آية", 100, 100 },
                    { 201, "سورة الأعلى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1592), "الإعدادية", 2, "صف 4", 1, "11 آية", 1, 1 },
                    { 202, "سورة الغاشية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1596), "الإعدادية", 3, "صف 5", 2, "12 آية", 2, 2 },
                    { 203, "سورة الفجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1600), "الإعدادية", 4, "صف 6", 3, "13 آية", 3, 3 },
                    { 204, "سورة البلد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1622), "الإعدادية", 5, "صف 1", 4, "14 آية", 4, 4 },
                    { 205, "سورة الشمس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1626), "الإعدادية", 1, "صف 2", 5, "15 آية", 5, 5 },
                    { 206, "سورة الليل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1630), "الإعدادية", 2, "صف 3", 6, "16 آية", 6, 6 },
                    { 207, "سورة الضحى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1634), "الإعدادية", 3, "صف 4", 7, "17 آية", 7, 7 },
                    { 208, "سورة الشرح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1640), "الإعدادية", 4, "صف 5", 8, "18 آية", 8, 8 },
                    { 209, "سورة التين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1644), "الإعدادية", 5, "صف 6", 9, "19 آية", 9, 9 },
                    { 210, "سورة العلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1647), "الإعدادية", 1, "صف 1", 10, "20 آية", 10, 10 },
                    { 211, "سورة القدر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1651), "الإعدادية", 2, "صف 2", 1, "21 آية", 11, 11 },
                    { 212, "سورة البينة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1655), "الإعدادية", 3, "صف 3", 2, "22 آية", 12, 12 },
                    { 213, "سورة الزلزلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1659), "الإعدادية", 4, "صف 4", 3, "23 آية", 13, 13 },
                    { 214, "سورة العاديات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1662), "الإعدادية", 5, "صف 5", 4, "24 آية", 14, 14 },
                    { 215, "سورة القارعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1684), "الإعدادية", 1, "صف 6", 5, "25 آية", 15, 15 },
                    { 216, "سورة التكاثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1688), "الإعدادية", 2, "صف 1", 6, "26 آية", 16, 16 },
                    { 217, "سورة العصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1692), "الإعدادية", 3, "صف 2", 7, "27 آية", 17, 17 },
                    { 218, "سورة الهمزة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1696), "الإعدادية", 4, "صف 3", 8, "28 آية", 18, 18 },
                    { 219, "سورة الفيل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1700), "الإعدادية", 5, "صف 4", 9, "29 آية", 19, 19 },
                    { 220, "سورة قريش", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1703), "الإعدادية", 1, "صف 5", 10, "10 آية", 20, 20 },
                    { 221, "سورة الماعون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1707), "الإعدادية", 2, "صف 6", 1, "11 آية", 21, 21 },
                    { 222, "سورة الكوثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1711), "الإعدادية", 3, "صف 1", 2, "12 آية", 22, 22 },
                    { 223, "سورة الكافرون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1717), "الإعدادية", 4, "صف 2", 3, "13 آية", 23, 23 },
                    { 224, "سورة النصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1721), "الإعدادية", 5, "صف 3", 4, "14 آية", 24, 24 },
                    { 225, "سورة المسد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1725), "الإعدادية", 1, "صف 4", 5, "15 آية", 25, 25 },
                    { 226, "سورة الإخلاص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1747), "الإعدادية", 2, "صف 5", 6, "16 آية", 26, 26 },
                    { 227, "سورة الفلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1750), "الإعدادية", 3, "صف 6", 7, "17 آية", 27, 27 },
                    { 228, "سورة الناس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1754), "الإعدادية", 4, "صف 1", 8, "18 آية", 28, 28 },
                    { 229, "سورة الفاتحة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1758), "الإعدادية", 5, "صف 2", 9, "19 آية", 29, 29 },
                    { 230, "سورة البقرة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1762), "الإعدادية", 1, "صف 3", 10, "20 آية", 30, 30 },
                    { 231, "سورة آل عمران", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1766), "الإعدادية", 2, "صف 4", 1, "21 آية", 31, 31 },
                    { 232, "سورة النساء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1770), "الإعدادية", 3, "صف 5", 2, "22 آية", 32, 32 },
                    { 233, "سورة المائدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1774), "الإعدادية", 4, "صف 6", 3, "23 آية", 33, 33 },
                    { 234, "سورة الأنعام", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1778), "الإعدادية", 5, "صف 1", 4, "24 آية", 34, 34 },
                    { 235, "سورة الأعراف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1782), "الإعدادية", 1, "صف 2", 5, "25 آية", 35, 35 },
                    { 236, "سورة الأنفال", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1786), "الإعدادية", 2, "صف 3", 6, "26 آية", 36, 36 },
                    { 237, "سورة التوبة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1808), "الإعدادية", 3, "صف 4", 7, "27 آية", 37, 37 },
                    { 238, "سورة يونس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1812), "الإعدادية", 4, "صف 5", 8, "28 آية", 38, 38 },
                    { 239, "سورة هود", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1816), "الإعدادية", 5, "صف 6", 9, "29 آية", 39, 39 },
                    { 240, "سورة يوسف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1819), "الإعدادية", 1, "صف 1", 10, "10 آية", 40, 40 },
                    { 241, "سورة الرعد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1823), "الإعدادية", 2, "صف 2", 1, "11 آية", 41, 41 },
                    { 242, "سورة إبراهيم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1836), "الإعدادية", 3, "صف 3", 2, "12 آية", 42, 42 },
                    { 243, "سورة الحجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1840), "الإعدادية", 4, "صف 4", 3, "13 آية", 43, 43 },
                    { 244, "سورة النحل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1843), "الإعدادية", 5, "صف 5", 4, "14 آية", 44, 44 },
                    { 245, "سورة الإسراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1847), "الإعدادية", 1, "صف 6", 5, "15 آية", 45, 45 },
                    { 246, "سورة الكهف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1851), "الإعدادية", 2, "صف 1", 6, "16 آية", 46, 46 },
                    { 247, "سورة مريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1855), "الإعدادية", 3, "صف 2", 7, "17 آية", 47, 47 },
                    { 248, "سورة طه", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1882), "الإعدادية", 4, "صف 3", 8, "18 آية", 48, 48 },
                    { 249, "سورة الأنبياء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1886), "الإعدادية", 5, "صف 4", 9, "19 آية", 49, 49 },
                    { 250, "سورة الحج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1890), "الإعدادية", 1, "صف 5", 10, "20 آية", 50, 50 },
                    { 251, "سورة المؤمنون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1894), "الإعدادية", 2, "صف 6", 1, "21 آية", 51, 51 },
                    { 252, "سورة النور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1898), "الإعدادية", 3, "صف 1", 2, "22 آية", 52, 52 },
                    { 253, "سورة الفرقان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1903), "الإعدادية", 4, "صف 2", 3, "23 آية", 53, 53 },
                    { 254, "سورة الشعراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1906), "الإعدادية", 5, "صف 3", 4, "24 آية", 54, 54 },
                    { 255, "سورة النمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1910), "الإعدادية", 1, "صف 4", 5, "25 آية", 55, 55 },
                    { 256, "سورة القصص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1914), "الإعدادية", 2, "صف 5", 6, "26 آية", 56, 56 },
                    { 257, "سورة العنكبوت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1918), "الإعدادية", 3, "صف 6", 7, "27 آية", 57, 57 },
                    { 258, "سورة الروم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1922), "الإعدادية", 4, "صف 1", 8, "28 آية", 58, 58 },
                    { 259, "سورة لقمان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1925), "الإعدادية", 5, "صف 2", 9, "29 آية", 59, 59 },
                    { 260, "سورة السجدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1953), "الإعدادية", 1, "صف 3", 10, "10 آية", 60, 60 },
                    { 261, "سورة الأحزاب", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1957), "الإعدادية", 2, "صف 4", 1, "11 آية", 61, 61 },
                    { 262, "سورة سبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1961), "الإعدادية", 3, "صف 5", 2, "12 آية", 62, 62 },
                    { 263, "سورة فاطر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1965), "الإعدادية", 4, "صف 6", 3, "13 آية", 63, 63 },
                    { 264, "سورة يس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1969), "الإعدادية", 5, "صف 1", 4, "14 آية", 64, 64 },
                    { 265, "سورة الصافات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1973), "الإعدادية", 1, "صف 2", 5, "15 آية", 65, 65 },
                    { 266, "سورة ص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1977), "الإعدادية", 2, "صف 3", 6, "16 آية", 66, 66 },
                    { 267, "سورة الزمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1980), "الإعدادية", 3, "صف 4", 7, "17 آية", 67, 67 },
                    { 268, "سورة غافر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1985), "الإعدادية", 4, "صف 5", 8, "18 آية", 68, 68 },
                    { 269, "سورة فصلت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1989), "الإعدادية", 5, "صف 6", 9, "19 آية", 69, 69 },
                    { 270, "سورة الشورى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1993), "الإعدادية", 1, "صف 1", 10, "20 آية", 70, 70 },
                    { 271, "سورة الزخرف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2015), "الإعدادية", 2, "صف 2", 1, "21 آية", 71, 71 },
                    { 272, "سورة الدخان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2019), "الإعدادية", 3, "صف 3", 2, "22 آية", 72, 72 },
                    { 273, "سورة الجاثية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2023), "الإعدادية", 4, "صف 4", 3, "23 آية", 73, 73 },
                    { 274, "سورة الأحقاف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2030), "الإعدادية", 5, "صف 5", 4, "24 آية", 74, 74 },
                    { 275, "سورة محمد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2034), "الإعدادية", 1, "صف 6", 5, "25 آية", 75, 75 },
                    { 276, "سورة الفتح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2038), "الإعدادية", 2, "صف 1", 6, "26 آية", 76, 76 },
                    { 277, "سورة الحجرات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2041), "الإعدادية", 3, "صف 2", 7, "27 آية", 77, 77 },
                    { 278, "سورة ق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2046), "الإعدادية", 4, "صف 3", 8, "28 آية", 78, 78 },
                    { 279, "سورة الذاريات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2050), "الإعدادية", 5, "صف 4", 9, "29 آية", 79, 79 },
                    { 280, "سورة الطور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2053), "الإعدادية", 1, "صف 5", 10, "10 آية", 80, 80 },
                    { 281, "سورة النجم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2057), "الإعدادية", 2, "صف 6", 1, "11 آية", 81, 81 },
                    { 282, "سورة القمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2079), "الإعدادية", 3, "صف 1", 2, "12 آية", 82, 82 },
                    { 283, "سورة الرحمن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2083), "الإعدادية", 4, "صف 2", 3, "13 آية", 83, 83 },
                    { 284, "سورة الواقعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2087), "الإعدادية", 5, "صف 3", 4, "14 آية", 84, 84 },
                    { 285, "سورة الحديد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2091), "الإعدادية", 1, "صف 4", 5, "15 آية", 85, 85 },
                    { 286, "سورة المجادلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2096), "الإعدادية", 2, "صف 5", 6, "16 آية", 86, 86 },
                    { 287, "سورة الحشر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2100), "الإعدادية", 3, "صف 6", 7, "17 آية", 87, 87 },
                    { 288, "سورة الممتحنة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2103), "الإعدادية", 4, "صف 1", 8, "18 آية", 88, 88 },
                    { 289, "سورة الصف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2109), "الإعدادية", 5, "صف 2", 9, "19 آية", 89, 89 },
                    { 290, "سورة الجمعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2113), "الإعدادية", 1, "صف 3", 10, "20 آية", 90, 90 },
                    { 291, "سورة المنافقون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2117), "الإعدادية", 2, "صف 4", 1, "21 آية", 91, 91 },
                    { 292, "سورة التغابن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2121), "الإعدادية", 3, "صف 5", 2, "22 آية", 92, 92 },
                    { 293, "سورة الطلاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2144), "الإعدادية", 4, "صف 6", 3, "23 آية", 93, 93 },
                    { 294, "سورة التحريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2148), "الإعدادية", 5, "صف 1", 4, "24 آية", 94, 94 },
                    { 295, "سورة الملك", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2152), "الإعدادية", 1, "صف 2", 5, "25 آية", 95, 95 },
                    { 296, "سورة القلم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2163), "الإعدادية", 2, "صف 3", 6, "26 آية", 96, 96 },
                    { 297, "سورة الحاقة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2166), "الإعدادية", 3, "صف 4", 7, "27 آية", 97, 97 },
                    { 298, "سورة المعارج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2170), "الإعدادية", 4, "صف 5", 8, "28 آية", 98, 98 },
                    { 299, "سورة نوح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2174), "الإعدادية", 5, "صف 6", 9, "29 آية", 99, 99 },
                    { 300, "سورة الجن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2178), "الإعدادية", 1, "صف 1", 10, "10 آية", 100, 100 },
                    { 301, "سورة المزمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2182), "الإعدادية", 2, "صف 2", 1, "11 آية", 1, 1 },
                    { 302, "سورة المدثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2188), "الإعدادية", 3, "صف 3", 2, "12 آية", 2, 2 },
                    { 303, "سورة القيامة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2193), "الإعدادية", 4, "صف 4", 3, "13 آية", 3, 3 },
                    { 304, "سورة الإنسان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2215), "الإعدادية", 5, "صف 5", 4, "14 آية", 4, 4 },
                    { 305, "سورة المرسلات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2219), "الإعدادية", 1, "صف 6", 5, "15 آية", 5, 5 },
                    { 306, "سورة النبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2222), "الإعدادية", 2, "صف 1", 6, "16 آية", 6, 6 },
                    { 307, "سورة النازعات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2226), "الإعدادية", 3, "صف 2", 7, "17 آية", 7, 7 },
                    { 308, "سورة عبس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2230), "الإعدادية", 4, "صف 3", 8, "18 آية", 8, 8 },
                    { 309, "سورة التكوير", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2234), "الإعدادية", 5, "صف 4", 9, "19 آية", 9, 9 },
                    { 310, "سورة الانفطار", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2238), "الإعدادية", 1, "صف 5", 10, "20 آية", 10, 10 },
                    { 311, "سورة المطففين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2242), "الإعدادية", 2, "صف 6", 1, "21 آية", 11, 11 },
                    { 312, "سورة الانشقاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2246), "الإعدادية", 3, "صف 1", 2, "22 آية", 12, 12 },
                    { 313, "سورة البروج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2249), "الإعدادية", 4, "صف 2", 3, "23 آية", 13, 13 },
                    { 314, "سورة الطارق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2253), "الإعدادية", 5, "صف 3", 4, "24 آية", 14, 14 },
                    { 315, "سورة الأعلى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2275), "الإعدادية", 1, "صف 4", 5, "25 آية", 15, 15 },
                    { 316, "سورة الغاشية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2279), "الإعدادية", 2, "صف 5", 6, "26 آية", 16, 16 },
                    { 317, "سورة الفجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2283), "الإعدادية", 3, "صف 6", 7, "27 آية", 17, 17 },
                    { 318, "سورة البلد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2287), "الإعدادية", 4, "صف 1", 8, "28 آية", 18, 18 },
                    { 319, "سورة الشمس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2290), "الإعدادية", 5, "صف 2", 9, "29 آية", 19, 19 },
                    { 320, "سورة الليل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2294), "الإعدادية", 1, "صف 3", 10, "10 آية", 20, 20 },
                    { 321, "سورة الضحى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2298), "الإعدادية", 2, "صف 4", 1, "11 آية", 21, 21 },
                    { 322, "سورة الشرح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2302), "الإعدادية", 3, "صف 5", 2, "12 آية", 22, 22 },
                    { 323, "سورة التين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2306), "الإعدادية", 4, "صف 6", 3, "13 آية", 23, 23 },
                    { 324, "سورة العلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2310), "الإعدادية", 5, "صف 1", 4, "14 آية", 24, 24 },
                    { 325, "سورة القدر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2314), "الإعدادية", 1, "صف 2", 5, "15 آية", 25, 25 },
                    { 326, "سورة البينة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2343), "الإعدادية", 2, "صف 3", 6, "16 آية", 26, 26 },
                    { 327, "سورة الزلزلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2347), "الإعدادية", 3, "صف 4", 7, "17 آية", 27, 27 },
                    { 328, "سورة العاديات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2351), "الإعدادية", 4, "صف 5", 8, "18 آية", 28, 28 },
                    { 329, "سورة القارعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2355), "الإعدادية", 5, "صف 6", 9, "19 آية", 29, 29 },
                    { 330, "سورة التكاثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2359), "الإعدادية", 1, "صف 1", 10, "20 آية", 30, 30 },
                    { 331, "سورة العصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2362), "الإعدادية", 2, "صف 2", 1, "21 آية", 31, 31 },
                    { 332, "سورة الهمزة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2366), "الإعدادية", 3, "صف 3", 2, "22 آية", 32, 32 },
                    { 333, "سورة الفيل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2370), "الإعدادية", 4, "صف 4", 3, "23 آية", 33, 33 },
                    { 334, "سورة قريش", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2374), "الثانوية", 5, "صف 5", 4, "24 آية", 34, 34 },
                    { 335, "سورة الماعون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2378), "الثانوية", 1, "صف 6", 5, "25 آية", 35, 35 },
                    { 336, "سورة الكوثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2381), "الثانوية", 2, "صف 1", 6, "26 آية", 36, 36 },
                    { 337, "سورة الكافرون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2403), "الثانوية", 3, "صف 2", 7, "27 آية", 37, 37 },
                    { 338, "سورة النصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2407), "الثانوية", 4, "صف 3", 8, "28 آية", 38, 38 },
                    { 339, "سورة المسد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2421), "الثانوية", 5, "صف 4", 9, "29 آية", 39, 39 },
                    { 340, "سورة الإخلاص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2425), "الثانوية", 1, "صف 5", 10, "10 آية", 40, 40 },
                    { 341, "سورة الفلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2429), "الثانوية", 2, "صف 6", 1, "11 آية", 41, 41 },
                    { 342, "سورة الناس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2433), "الثانوية", 3, "صف 1", 2, "12 آية", 42, 42 },
                    { 343, "سورة الفاتحة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2436), "الثانوية", 4, "صف 2", 3, "13 آية", 43, 43 },
                    { 344, "سورة البقرة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2440), "الثانوية", 5, "صف 3", 4, "14 آية", 44, 44 },
                    { 345, "سورة آل عمران", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2444), "الثانوية", 1, "صف 4", 5, "15 آية", 45, 45 },
                    { 346, "سورة النساء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2448), "الثانوية", 2, "صف 5", 6, "16 آية", 46, 46 },
                    { 347, "سورة المائدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2452), "الثانوية", 3, "صف 6", 7, "17 آية", 47, 47 },
                    { 348, "سورة الأنعام", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2474), "الثانوية", 4, "صف 1", 8, "18 آية", 48, 48 },
                    { 349, "سورة الأعراف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2478), "الثانوية", 5, "صف 2", 9, "19 آية", 49, 49 },
                    { 350, "سورة الأنفال", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2493), "الثانوية", 1, "صف 3", 10, "20 آية", 50, 50 },
                    { 351, "سورة التوبة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2497), "الثانوية", 2, "صف 4", 1, "21 آية", 51, 51 },
                    { 352, "سورة يونس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2506), "الثانوية", 3, "صف 5", 2, "22 آية", 52, 52 },
                    { 353, "سورة هود", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2509), "الثانوية", 4, "صف 6", 3, "23 آية", 53, 53 },
                    { 354, "سورة يوسف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2513), "الثانوية", 5, "صف 1", 4, "24 آية", 54, 54 },
                    { 355, "سورة الرعد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2517), "الثانوية", 1, "صف 2", 5, "25 آية", 55, 55 },
                    { 356, "سورة إبراهيم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2521), "الثانوية", 2, "صف 3", 6, "26 آية", 56, 56 },
                    { 357, "سورة الحجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2524), "الثانوية", 3, "صف 4", 7, "27 آية", 57, 57 },
                    { 358, "سورة النحل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2528), "الثانوية", 4, "صف 5", 8, "28 آية", 58, 58 },
                    { 359, "سورة الإسراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2532), "الثانوية", 5, "صف 6", 9, "29 آية", 59, 59 },
                    { 360, "سورة الكهف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2554), "الثانوية", 1, "صف 1", 10, "10 آية", 60, 60 },
                    { 361, "سورة مريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2558), "الثانوية", 2, "صف 2", 1, "11 آية", 61, 61 },
                    { 362, "سورة طه", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2561), "الثانوية", 3, "صف 3", 2, "12 آية", 62, 62 },
                    { 363, "سورة الأنبياء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2565), "الثانوية", 4, "صف 4", 3, "13 آية", 63, 63 },
                    { 364, "سورة الحج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2569), "الثانوية", 5, "صف 5", 4, "14 آية", 64, 64 },
                    { 365, "سورة المؤمنون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2578), "الثانوية", 1, "صف 6", 5, "15 آية", 65, 65 },
                    { 366, "سورة النور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2581), "الثانوية", 2, "صف 1", 6, "16 آية", 66, 66 },
                    { 367, "سورة الفرقان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2585), "الثانوية", 3, "صف 2", 7, "17 آية", 67, 67 },
                    { 368, "سورة الشعراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2589), "الثانوية", 4, "صف 3", 8, "18 آية", 68, 68 },
                    { 369, "سورة النمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2593), "الثانوية", 5, "صف 4", 9, "19 آية", 69, 69 },
                    { 370, "سورة القصص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2596), "الثانوية", 1, "صف 5", 10, "20 آية", 70, 70 },
                    { 371, "سورة العنكبوت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2619), "الثانوية", 2, "صف 6", 1, "21 آية", 71, 71 },
                    { 372, "سورة الروم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2622), "الثانوية", 3, "صف 1", 2, "22 آية", 72, 72 },
                    { 373, "سورة لقمان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2626), "الثانوية", 4, "صف 2", 3, "23 آية", 73, 73 },
                    { 374, "سورة السجدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2630), "الثانوية", 5, "صف 3", 4, "24 آية", 74, 74 },
                    { 375, "سورة الأحزاب", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2634), "الثانوية", 1, "صف 4", 5, "25 آية", 75, 75 },
                    { 376, "سورة سبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2638), "الثانوية", 2, "صف 5", 6, "26 آية", 76, 76 },
                    { 377, "سورة فاطر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2641), "الثانوية", 3, "صف 6", 7, "27 آية", 77, 77 },
                    { 378, "سورة يس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2645), "الثانوية", 4, "صف 1", 8, "28 آية", 78, 78 },
                    { 379, "سورة الصافات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2649), "الثانوية", 5, "صف 2", 9, "29 آية", 79, 79 },
                    { 380, "سورة ص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2656), "الثانوية", 1, "صف 3", 10, "10 آية", 80, 80 },
                    { 381, "سورة الزمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2660), "الثانوية", 2, "صف 4", 1, "11 آية", 81, 81 },
                    { 382, "سورة غافر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2682), "الثانوية", 3, "صف 5", 2, "12 آية", 82, 82 },
                    { 383, "سورة فصلت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2686), "الثانوية", 4, "صف 6", 3, "13 آية", 83, 83 },
                    { 384, "سورة الشورى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2690), "الثانوية", 5, "صف 1", 4, "14 آية", 84, 84 },
                    { 385, "سورة الزخرف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2694), "الثانوية", 1, "صف 2", 5, "15 آية", 85, 85 },
                    { 386, "سورة الدخان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2697), "الثانوية", 2, "صف 3", 6, "16 آية", 86, 86 },
                    { 387, "سورة الجاثية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2701), "الثانوية", 3, "صف 4", 7, "17 آية", 87, 87 },
                    { 388, "سورة الأحقاف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2705), "الثانوية", 4, "صف 5", 8, "18 آية", 88, 88 },
                    { 389, "سورة محمد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2709), "الثانوية", 5, "صف 6", 9, "19 آية", 89, 89 },
                    { 390, "سورة الفتح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2712), "الثانوية", 1, "صف 1", 10, "20 آية", 90, 90 },
                    { 391, "سورة الحجرات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2716), "الثانوية", 2, "صف 2", 1, "21 آية", 91, 91 },
                    { 392, "سورة ق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2720), "الثانوية", 3, "صف 3", 2, "22 آية", 92, 92 },
                    { 393, "سورة الذاريات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2744), "الثانوية", 4, "صف 4", 3, "23 آية", 93, 93 },
                    { 394, "سورة الطور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2748), "الثانوية", 5, "صف 5", 4, "24 آية", 94, 94 },
                    { 395, "سورة النجم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2751), "الثانوية", 1, "صف 6", 5, "25 آية", 95, 95 },
                    { 396, "سورة القمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2755), "الثانوية", 2, "صف 1", 6, "26 آية", 96, 96 },
                    { 397, "سورة الرحمن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2759), "الثانوية", 3, "صف 2", 7, "27 آية", 97, 97 },
                    { 398, "سورة الواقعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2763), "الثانوية", 4, "صف 3", 8, "28 آية", 98, 98 },
                    { 399, "سورة الحديد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2767), "الثانوية", 5, "صف 4", 9, "29 آية", 99, 99 },
                    { 400, "سورة المجادلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2770), "الثانوية", 1, "صف 5", 10, "10 آية", 100, 100 },
                    { 401, "سورة الحشر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2774), "الثانوية", 2, "صف 6", 1, "11 آية", 1, 1 },
                    { 402, "سورة الممتحنة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2778), "الثانوية", 3, "صف 1", 2, "12 آية", 2, 2 },
                    { 403, "سورة الصف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2782), "الثانوية", 4, "صف 2", 3, "13 آية", 3, 3 },
                    { 404, "سورة الجمعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2813), "الثانوية", 5, "صف 3", 4, "14 آية", 4, 4 },
                    { 405, "سورة المنافقون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2817), "الثانوية", 1, "صف 4", 5, "15 آية", 5, 5 },
                    { 406, "سورة التغابن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2821), "الثانوية", 2, "صف 5", 6, "16 آية", 6, 6 },
                    { 407, "سورة الطلاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2825), "الثانوية", 3, "صف 6", 7, "17 آية", 7, 7 },
                    { 408, "سورة التحريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2829), "الثانوية", 4, "صف 1", 8, "18 آية", 8, 8 },
                    { 409, "سورة الملك", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2832), "الثانوية", 5, "صف 2", 9, "19 آية", 9, 9 },
                    { 410, "سورة القلم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2836), "الثانوية", 1, "صف 3", 10, "20 آية", 10, 10 },
                    { 411, "سورة الحاقة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2840), "الثانوية", 2, "صف 4", 1, "21 آية", 11, 11 },
                    { 412, "سورة المعارج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2844), "الثانوية", 3, "صف 5", 2, "22 آية", 12, 12 },
                    { 413, "سورة نوح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2847), "الثانوية", 4, "صف 6", 3, "23 آية", 13, 13 },
                    { 414, "سورة الجن", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2851), "الثانوية", 5, "صف 1", 4, "24 آية", 14, 14 },
                    { 415, "سورة المزمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2873), "الثانوية", 1, "صف 2", 5, "25 آية", 15, 15 },
                    { 416, "سورة المدثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2877), "الثانوية", 2, "صف 3", 6, "26 آية", 16, 16 },
                    { 417, "سورة القيامة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2881), "الثانوية", 3, "صف 4", 7, "27 آية", 17, 17 },
                    { 418, "سورة الإنسان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2885), "الثانوية", 4, "صف 5", 8, "28 آية", 18, 18 },
                    { 419, "سورة المرسلات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2891), "الثانوية", 5, "صف 6", 9, "29 آية", 19, 19 },
                    { 420, "سورة النبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2895), "الثانوية", 1, "صف 1", 10, "10 آية", 20, 20 },
                    { 421, "سورة النازعات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2899), "الثانوية", 2, "صف 2", 1, "11 آية", 21, 21 },
                    { 422, "سورة عبس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2903), "الثانوية", 3, "صف 3", 2, "12 آية", 22, 22 },
                    { 423, "سورة التكوير", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2906), "الثانوية", 4, "صف 4", 3, "13 آية", 23, 23 },
                    { 424, "سورة الانفطار", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2910), "الثانوية", 5, "صف 5", 4, "14 آية", 24, 24 },
                    { 425, "سورة المطففين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2914), "الثانوية", 1, "صف 6", 5, "15 آية", 25, 25 },
                    { 426, "سورة الانشقاق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2937), "الثانوية", 2, "صف 1", 6, "16 آية", 26, 26 },
                    { 427, "سورة البروج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2940), "الثانوية", 3, "صف 2", 7, "17 آية", 27, 27 },
                    { 428, "سورة الطارق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2944), "الثانوية", 4, "صف 3", 8, "18 آية", 28, 28 },
                    { 429, "سورة الأعلى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2948), "الثانوية", 5, "صف 4", 9, "19 آية", 29, 29 },
                    { 430, "سورة الغاشية", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2952), "الثانوية", 1, "صف 5", 10, "20 آية", 30, 30 },
                    { 431, "سورة الفجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2956), "الثانوية", 2, "صف 6", 1, "21 آية", 31, 31 },
                    { 432, "سورة البلد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2959), "الثانوية", 3, "صف 1", 2, "22 آية", 32, 32 },
                    { 433, "سورة الشمس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2963), "الثانوية", 4, "صف 2", 3, "23 آية", 33, 33 },
                    { 434, "سورة الليل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2970), "الثانوية", 5, "صف 3", 4, "24 آية", 34, 34 },
                    { 435, "سورة الضحى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2973), "الثانوية", 1, "صف 4", 5, "25 آية", 35, 35 },
                    { 436, "سورة الشرح", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2977), "الثانوية", 2, "صف 5", 6, "26 آية", 36, 36 },
                    { 437, "سورة التين", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3000), "الثانوية", 3, "صف 6", 7, "27 آية", 37, 37 },
                    { 438, "سورة العلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3003), "الثانوية", 4, "صف 1", 8, "28 آية", 38, 38 },
                    { 439, "سورة القدر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3008), "الثانوية", 5, "صف 2", 9, "29 آية", 39, 39 },
                    { 440, "سورة البينة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3012), "الثانوية", 1, "صف 3", 10, "10 آية", 40, 40 },
                    { 441, "سورة الزلزلة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3015), "الثانوية", 2, "صف 4", 1, "11 آية", 41, 41 },
                    { 442, "سورة العاديات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3019), "الثانوية", 3, "صف 5", 2, "12 آية", 42, 42 },
                    { 443, "سورة القارعة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3023), "الثانوية", 4, "صف 6", 3, "13 آية", 43, 43 },
                    { 444, "سورة التكاثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3027), "الثانوية", 5, "صف 1", 4, "14 آية", 44, 44 },
                    { 445, "سورة العصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3030), "الثانوية", 1, "صف 2", 5, "15 آية", 45, 45 },
                    { 446, "سورة الهمزة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3034), "الثانوية", 2, "صف 3", 6, "16 آية", 46, 46 },
                    { 447, "سورة الفيل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3038), "الثانوية", 3, "صف 4", 7, "17 آية", 47, 47 },
                    { 448, "سورة قريش", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3060), "الثانوية", 4, "صف 5", 8, "18 آية", 48, 48 },
                    { 449, "سورة الماعون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3064), "الثانوية", 5, "صف 6", 9, "19 آية", 49, 49 },
                    { 450, "سورة الكوثر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3068), "الثانوية", 1, "صف 1", 10, "20 آية", 50, 50 },
                    { 451, "سورة الكافرون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3072), "الثانوية", 2, "صف 2", 1, "21 آية", 51, 51 },
                    { 452, "سورة النصر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3075), "الثانوية", 3, "صف 3", 2, "22 آية", 52, 52 },
                    { 453, "سورة المسد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3079), "الثانوية", 4, "صف 4", 3, "23 آية", 53, 53 },
                    { 454, "سورة الإخلاص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3083), "الثانوية", 5, "صف 5", 4, "24 آية", 54, 54 },
                    { 455, "سورة الفلق", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3087), "الثانوية", 1, "صف 6", 5, "25 آية", 55, 55 },
                    { 456, "سورة الناس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3090), "الثانوية", 2, "صف 1", 6, "26 آية", 56, 56 },
                    { 457, "سورة الفاتحة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3094), "الثانوية", 3, "صف 2", 7, "27 آية", 57, 57 },
                    { 458, "سورة البقرة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3105), "الثانوية", 4, "صف 3", 8, "28 آية", 58, 58 },
                    { 459, "سورة آل عمران", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3128), "الثانوية", 5, "صف 4", 9, "29 آية", 59, 59 },
                    { 460, "سورة النساء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3131), "الثانوية", 1, "صف 5", 10, "10 آية", 60, 60 },
                    { 461, "سورة المائدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3135), "الثانوية", 2, "صف 6", 1, "11 آية", 61, 61 },
                    { 462, "سورة الأنعام", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3139), "الثانوية", 3, "صف 1", 2, "12 آية", 62, 62 },
                    { 463, "سورة الأعراف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3143), "الثانوية", 4, "صف 2", 3, "13 آية", 63, 63 },
                    { 464, "سورة الأنفال", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3147), "الثانوية", 5, "صف 3", 4, "14 آية", 64, 64 },
                    { 465, "سورة التوبة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3150), "الثانوية", 1, "صف 4", 5, "15 آية", 65, 65 },
                    { 466, "سورة يونس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3154), "الثانوية", 2, "صف 5", 6, "16 آية", 66, 66 },
                    { 467, "سورة هود", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3158), "الثانوية", 3, "صف 6", 7, "17 آية", 67, 67 },
                    { 468, "سورة يوسف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3162), "الثانوية", 4, "صف 1", 8, "18 آية", 68, 68 },
                    { 469, "سورة الرعد", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3165), "الثانوية", 5, "صف 2", 9, "19 آية", 69, 69 },
                    { 470, "سورة إبراهيم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3169), "الثانوية", 1, "صف 3", 10, "20 آية", 70, 70 },
                    { 471, "سورة الحجر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3191), "الثانوية", 2, "صف 4", 1, "21 آية", 71, 71 },
                    { 472, "سورة النحل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3195), "الثانوية", 3, "صف 5", 2, "22 آية", 72, 72 },
                    { 473, "سورة الإسراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3203), "الثانوية", 4, "صف 6", 3, "23 آية", 73, 73 },
                    { 474, "سورة الكهف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3207), "الثانوية", 5, "صف 1", 4, "24 آية", 74, 74 },
                    { 475, "سورة مريم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3211), "الثانوية", 1, "صف 2", 5, "25 آية", 75, 75 },
                    { 476, "سورة طه", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3215), "الثانوية", 2, "صف 3", 6, "26 آية", 76, 76 },
                    { 477, "سورة الأنبياء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3219), "الثانوية", 3, "صف 4", 7, "27 آية", 77, 77 },
                    { 478, "سورة الحج", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3222), "الثانوية", 4, "صف 5", 8, "28 آية", 78, 78 },
                    { 479, "سورة المؤمنون", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3226), "الثانوية", 5, "صف 6", 9, "29 آية", 79, 79 },
                    { 480, "سورة النور", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3230), "الثانوية", 1, "صف 1", 10, "10 آية", 80, 80 },
                    { 481, "سورة الفرقان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3234), "الثانوية", 2, "صف 2", 1, "11 آية", 81, 81 },
                    { 482, "سورة الشعراء", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3256), "الثانوية", 3, "صف 3", 2, "12 آية", 82, 82 },
                    { 483, "سورة النمل", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3260), "الثانوية", 4, "صف 4", 3, "13 آية", 83, 83 },
                    { 484, "سورة القصص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3263), "الثانوية", 5, "صف 5", 4, "14 آية", 84, 84 },
                    { 485, "سورة العنكبوت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3267), "الثانوية", 1, "صف 6", 5, "15 آية", 85, 85 },
                    { 486, "سورة الروم", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3271), "الثانوية", 2, "صف 1", 6, "16 آية", 86, 86 },
                    { 487, "سورة لقمان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3275), "الثانوية", 3, "صف 2", 7, "17 آية", 87, 87 },
                    { 488, "سورة السجدة", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3282), "الثانوية", 4, "صف 3", 8, "18 آية", 88, 88 },
                    { 489, "سورة الأحزاب", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3286), "الثانوية", 5, "صف 4", 9, "19 آية", 89, 89 },
                    { 490, "سورة سبأ", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3290), "الثانوية", 1, "صف 5", 10, "20 آية", 90, 90 },
                    { 491, "سورة فاطر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3294), "الثانوية", 2, "صف 6", 1, "21 آية", 91, 91 },
                    { 492, "سورة يس", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3297), "الثانوية", 3, "صف 1", 2, "22 آية", 92, 92 },
                    { 493, "سورة الصافات", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3301), "الثانوية", 4, "صف 2", 3, "23 آية", 93, 93 },
                    { 494, "سورة ص", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3305), "الثانوية", 5, "صف 3", 4, "24 آية", 94, 94 },
                    { 495, "سورة الزمر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3309), "الثانوية", 1, "صف 4", 5, "25 آية", 95, 95 },
                    { 496, "سورة غافر", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3313), "الثانوية", 2, "صف 5", 6, "26 آية", 96, 96 },
                    { 497, "سورة فصلت", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3316), "الثانوية", 3, "صف 6", 7, "27 آية", 97, 97 },
                    { 498, "سورة الشورى", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3320), "الثانوية", 4, "صف 1", 8, "28 آية", 98, 98 },
                    { 499, "سورة الزخرف", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3324), "الثانوية", 5, "صف 2", 9, "29 آية", 99, 99 },
                    { 500, "سورة الدخان", new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3328), "الثانوية", 1, "صف 3", 10, "10 آية", 100, 100 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActivitiesImages_ActivityId",
                table: "ActivitiesImages",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_AppreciationID",
                table: "AppreciationAndGrades",
                column: "AppreciationID");

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID");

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
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorization_StudentID",
                table: "DailyMemorization",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_DailyMemorizationID",
                table: "DailyMemorizationMistakes",
                column: "DailyMemorizationID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_MistakeTypeID",
                table: "DailyMemorizationMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReview_StudentID",
                table: "DailyReview",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_DailyReviewID",
                table: "DailyReviewMistakes",
                column: "DailyReviewID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_MistakeTypeID",
                table: "DailyReviewMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ExamTypeId",
                table: "Exam",
                column: "ExamTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ManhajID",
                table: "Exam",
                column: "ManhajID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_StudentID",
                table: "Exam",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_StudentID1",
                table: "Exam",
                column: "StudentID1");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_ExamID",
                table: "ExamMistakes",
                column: "ExamID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_MistakeTypeID",
                table: "ExamMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Halaqa_AcademicYearID",
                table: "Halaqa",
                column: "AcademicYearID");

            migrationBuilder.CreateIndex(
                name: "IX_Halaqa_TeacherID",
                table: "Halaqa",
                column: "TeacherID");

            migrationBuilder.CreateIndex(
                name: "IX_HalaqaManhaj_HalaqaID",
                table: "HalaqaManhaj",
                column: "HalaqaID");

            migrationBuilder.CreateIndex(
                name: "IX_HalaqaManhaj_ManhajID",
                table: "HalaqaManhaj",
                column: "ManhajID");

            migrationBuilder.CreateIndex(
                name: "UQ_Center_Role_Metric",
                table: "LeaderboardCriteria",
                columns: new[] { "RoleType", "Metric" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Manhaj_StudentID",
                table: "Manhaj",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "UQ__MistakeT__737584F657A52FEA",
                table: "MistakeType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Path_Halaqa_Relationship_HalaqaID",
                table: "Path_Halaqa_Relationship",
                column: "HalaqaID");

            migrationBuilder.CreateIndex(
                name: "IX_Path_Halaqa_Relationship_MemorizationPathPathId",
                table: "Path_Halaqa_Relationship",
                column: "MemorizationPathPathId");

            migrationBuilder.CreateIndex(
                name: "IX_Student_HalaqaID",
                table: "Student",
                column: "HalaqaID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_ParentID",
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
                name: "IX_Teacher_PersonID",
                table: "Teacher",
                column: "PersonID");

            migrationBuilder.CreateIndex(
                name: "IX_Teacher_UserId",
                table: "Teacher",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAttendance_TeacherID",
                table: "TeacherAttendance",
                column: "TeacherID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivitiesImages");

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
                name: "CenterRequests");

            migrationBuilder.DropTable(
                name: "DailyMemorizationMistakes");

            migrationBuilder.DropTable(
                name: "DailyReviewMistakes");

            migrationBuilder.DropTable(
                name: "ExamMistakes");

            migrationBuilder.DropTable(
                name: "HalaqaManhaj");

            migrationBuilder.DropTable(
                name: "LeaderboardCriteria");

            migrationBuilder.DropTable(
                name: "NotificationLog");

            migrationBuilder.DropTable(
                name: "NotificationSchedule");

            migrationBuilder.DropTable(
                name: "Path_Halaqa_Relationship");

            migrationBuilder.DropTable(
                name: "StudentAttendance");

            migrationBuilder.DropTable(
                name: "TeacherAttendance");

            migrationBuilder.DropTable(
                name: "Activities");

            migrationBuilder.DropTable(
                name: "Appreciations");

            migrationBuilder.DropTable(
                name: "GradesType");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DailyMemorization");

            migrationBuilder.DropTable(
                name: "DailyReview");

            migrationBuilder.DropTable(
                name: "Exam");

            migrationBuilder.DropTable(
                name: "MistakeType");

            migrationBuilder.DropTable(
                name: "MemorizationPath");

            migrationBuilder.DropTable(
                name: "ExamType");

            migrationBuilder.DropTable(
                name: "Manhaj");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Halaqa");

            migrationBuilder.DropTable(
                name: "Parents");

            migrationBuilder.DropTable(
                name: "AcademicYear");

            migrationBuilder.DropTable(
                name: "Teacher");

            migrationBuilder.DropTable(
                name: "People");
        }
    }
}
