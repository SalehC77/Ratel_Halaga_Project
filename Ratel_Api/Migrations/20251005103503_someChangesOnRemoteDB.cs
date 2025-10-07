using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class someChangesOnRemoteDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Student_Evalution",
                table: "StudentEvaluation");

            migrationBuilder.DropTable(
                name: "DailyEvaluation");

            migrationBuilder.DropTable(
                name: "EvaluationMistake");

            migrationBuilder.AddColumn<int>(
                name: "ExamTypeId",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ManahjID",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentAppreciation",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentGrade",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentID",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Appreciation",
                table: "DailyReview",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StudentGrade",
                table: "DailyReview",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentID",
                table: "DailyReview",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Appreciation",
                table: "DailyMemorization",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StudentGrade",
                table: "DailyMemorization",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudentID",
                table: "DailyMemorization",
                type: "int",
                nullable: false,
                defaultValue: 0);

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

            migrationBuilder.CreateTable(
                name: "GradesType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradesType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendances",
                columns: table => new
                {
                    StudentAttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecordedBy = table.Column<int>(type: "int", nullable: true),
                    RecordedByNavigationId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAttendances", x => x.StudentAttendanceId);
                    table.ForeignKey(
                        name: "FK_StudentAttendances_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "StudentID");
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

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ExamTypeId",
                table: "Exam",
                column: "ExamTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_ManahjID",
                table: "Exam",
                column: "ManahjID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_StudentID",
                table: "Exam",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReview_StudentID",
                table: "DailyReview",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorization_StudentID",
                table: "DailyMemorization",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_AppreciationID",
                table: "AppreciationAndGrades",
                column: "AppreciationID");

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_DailyMemorizationID",
                table: "DailyMemorizationMistakes",
                column: "DailyMemorizationID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMemorizationMistakes_MistakeTypeID",
                table: "DailyMemorizationMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_DailyReviewID",
                table: "DailyReviewMistakes",
                column: "DailyReviewID");

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_MistakeTypeID",
                table: "DailyReviewMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_ExamID",
                table: "ExamMistakes",
                column: "ExamID");

            migrationBuilder.CreateIndex(
                name: "IX_ExamMistakes_MistakeTypeID",
                table: "ExamMistakes",
                column: "MistakeTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendances_StudentId",
                table: "StudentAttendances",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyMemorization_Student_StudentID",
                table: "DailyMemorization",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "StudentID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReview_Student_StudentID",
                table: "DailyReview",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "StudentID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_ExamType_ExamTypeId",
                table: "Exam",
                column: "ExamTypeId",
                principalTable: "ExamType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_Manhaj_ManahjID",
                table: "Exam",
                column: "ManahjID",
                principalTable: "Manhaj",
                principalColumn: "ManhajID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_Student_StudentID",
                table: "Exam",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "StudentID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentEvaluation_Student_StudentId",
                table: "StudentEvaluation",
                column: "StudentId",
                principalTable: "Student",
                principalColumn: "StudentID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyMemorization_Student_StudentID",
                table: "DailyMemorization");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyReview_Student_StudentID",
                table: "DailyReview");

            migrationBuilder.DropForeignKey(
                name: "FK_Exam_ExamType_ExamTypeId",
                table: "Exam");

            migrationBuilder.DropForeignKey(
                name: "FK_Exam_Manhaj_ManahjID",
                table: "Exam");

            migrationBuilder.DropForeignKey(
                name: "FK_Exam_Student_StudentID",
                table: "Exam");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentEvaluation_Student_StudentId",
                table: "StudentEvaluation");

            migrationBuilder.DropTable(
                name: "AppreciationAndGrades");

            migrationBuilder.DropTable(
                name: "DailyMemorizationMistakes");

            migrationBuilder.DropTable(
                name: "DailyReviewMistakes");

            migrationBuilder.DropTable(
                name: "ExamMistakes");

            migrationBuilder.DropTable(
                name: "StudentAttendances");

            migrationBuilder.DropTable(
                name: "Appreciations");

            migrationBuilder.DropTable(
                name: "GradesType");

            migrationBuilder.DropIndex(
                name: "IX_Exam_ExamTypeId",
                table: "Exam");

            migrationBuilder.DropIndex(
                name: "IX_Exam_ManahjID",
                table: "Exam");

            migrationBuilder.DropIndex(
                name: "IX_Exam_StudentID",
                table: "Exam");

            migrationBuilder.DropIndex(
                name: "IX_DailyReview_StudentID",
                table: "DailyReview");

            migrationBuilder.DropIndex(
                name: "IX_DailyMemorization_StudentID",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "ExamTypeId",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "ManahjID",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "StudentAppreciation",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "StudentGrade",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "Appreciation",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "StudentGrade",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "Appreciation",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "StudentGrade",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "DailyMemorization");

            migrationBuilder.CreateTable(
                name: "DailyEvaluation",
                columns: table => new
                {
                    DailyEvaluationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    AttendanceStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    MemorizeScore = table.Column<double>(type: "float", nullable: true),
                    ReviewScore = table.Column<double>(type: "float", nullable: true),
                    TotalScore = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyEvaluation", x => x.DailyEvaluationID);
                    table.ForeignKey(
                        name: "FK_DailyEvaluation_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EvaluationMistake",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    MistakeTypeId = table.Column<int>(type: "int", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false),
                    EvaluationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Evaluati__3214EC072DC68AC4", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluationMistake",
                        column: x => x.MistakeTypeId,
                        principalTable: "MistakeType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyEvaluation_StudentID",
                table: "DailyEvaluation",
                column: "StudentID");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationMistake_MistakeTypeId",
                table: "EvaluationMistake",
                column: "MistakeTypeId");

            migrationBuilder.CreateIndex(
                name: "UQ_EvalMistake",
                table: "EvaluationMistake",
                columns: new[] { "EvaluationId", "MistakeTypeId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Student_Evalution",
                table: "StudentEvaluation",
                column: "StudentId",
                principalTable: "Student",
                principalColumn: "StudentID");
        }
    }
}
