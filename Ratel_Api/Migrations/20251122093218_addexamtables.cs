using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addexamtables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exam_Appreciation_AppreciationId",
                table: "Exam");

            migrationBuilder.DropTable(
                name: "ExamMistakes");

            migrationBuilder.DropIndex(
                name: "IX_Exam_AppreciationId",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "AppreciationId",
                table: "Exam");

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

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "257716df-e834-45af-b597-5dd68d98bf0a", "AQAAAAIAAYagAAAAEEjOlaPPrFd1njvnavOfGUIdBFjDvOr4XD5NkViZmwz1tS4i0BknCSBUHEOrv3odiA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "01c8aed4-9a07-40aa-89ea-ab779686d606", "AQAAAAIAAYagAAAAEGFntfdTaJH11RG7fvqJkdu7gMKhF6bTi4u6MgXj1gkki1ELU7l+HSo/7er8kwHgAQ==" });

            migrationBuilder.InsertData(
                table: "ExamType",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "شهري" },
                    { 2, "نهائي" }
                });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(2663));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3686));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3799));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3875));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4021));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4029));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4066));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4231));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4317));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4323));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4335));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4341));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4353));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4370));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4430));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4436));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4442));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4454));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4460));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4479));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4491));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4538));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4544));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4568));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4603));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4666));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4685));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4691));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4710));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4724));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4737));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4744));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4784));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 11, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 11, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 11, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 11, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 11, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 11, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 11, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 11, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 11, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 11, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 11, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 11, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                column: "date",
                value: new DateOnly(2025, 9, 1));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "date",
                value: new DateOnly(2025, 8, 24));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 14) });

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentExamMistakes");

            migrationBuilder.DropTable(
                name: "StudentMemorizationExams");

            migrationBuilder.DropTable(
                name: "StudentExam");

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.AddColumn<int>(
                name: "AppreciationId",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ExamMistakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    MemorizationExamExamId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamMistakes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamMistakes_Exam_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamMistakes_MemorizationExams_MemorizationExamExamId",
                        column: x => x.MemorizationExamExamId,
                        principalTable: "MemorizationExams",
                        principalColumn: "ExamId");
                    table.ForeignKey(
                        name: "FK_ExamMistakes_MistakeType_MistakeTypeId",
                        column: x => x.MistakeTypeId,
                        principalTable: "MistakeType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "3a689a2b-ef7a-4971-bb9c-2754ca1f1582", "AQAAAAIAAYagAAAAEGwcDknfPWn/5g1PYRFRYhrOJUdlu4i0jIOo9ycq7C2IMjOy37uMEnvtsuKm0fXgYQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "3b77f7e9-3b81-4cdc-990c-9c36273328f1", "AQAAAAIAAYagAAAAEHzqVK+GM6NDdbp0uTt8SbuutxVWbV9HEhIIJZQasPN8yHzPFzTb4PVcJZ40r89t3A==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4859));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4865));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4871));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4878));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4890));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4952));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4965));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4989));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(4995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5014));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5055));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5062));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5076));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5089));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5095));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5113));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5119));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5125));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5131));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5167));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5173));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5186));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5192));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5198));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5204));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5216));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5235));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5241));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5277));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5284));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5308));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5343));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5356));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5368));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5411));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5417));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5441));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5461));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5480));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5486));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5535));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5541));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5617));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5635));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5647));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5653));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5665));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5671));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5677));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 21, 20, 57, 19, 948, DateTimeKind.Local).AddTicks(5683));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 11, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 11, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 11, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 11, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 11, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 11, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 11, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 11, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 11, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 11, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 11, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 11, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 11, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 11, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                column: "date",
                value: new DateOnly(2025, 8, 31));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "date",
                value: new DateOnly(2025, 8, 23));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 8, 13) });

            migrationBuilder.CreateIndex(
                name: "IX_Exam_AppreciationId",
                table: "Exam",
                column: "AppreciationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_ExamId",
                table: "ExamMistakes",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_MemorizationExamExamId",
                table: "ExamMistakes",
                column: "MemorizationExamExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_MistakeTypeId",
                table: "ExamMistakes",
                column: "MistakeTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_Appreciation_AppreciationId",
                table: "Exam",
                column: "AppreciationId",
                principalTable: "Appreciation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
