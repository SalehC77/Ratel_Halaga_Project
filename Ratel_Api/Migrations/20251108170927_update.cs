using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropTable(
                name: "DailyMemorizationMistakes");

            migrationBuilder.DropTable(
                name: "GradesType");

            migrationBuilder.DropTable(
                name: "TeacherAttendance");

            migrationBuilder.DropTable(
                name: "DailyMemorization");

            migrationBuilder.DropIndex(
                name: "IX_AppreciationAndGrades_GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "StudentAppreciation",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "StudentGrade",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "Appreciation",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "Surah",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "DailyReviewMistakes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "StudentGrade",
                table: "DailyReview",
                newName: "AppreciationID");

            migrationBuilder.AlterColumn<int>(
                name: "ManhajID",
                table: "Exam",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AppreciationID",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseScore",
                table: "Exam",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalScore",
                table: "Exam",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FromNumber",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "FromSurah",
                table: "Exam",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Penalty",
                table: "Exam",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ToNumber",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ToSurah",
                table: "Exam",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DailyMeorizationId",
                table: "DailyReviewMistakes",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseScore",
                table: "DailyReview",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalScore",
                table: "DailyReview",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FromSurah",
                table: "DailyReview",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Penalty",
                table: "DailyReview",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "ToSurah",
                table: "DailyReview",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "DailyMeorizations",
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
                    Penalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AppreciationID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyMeorizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DailyMeorizations_Student_StudentID",
                        column: x => x.StudentID,
                        principalTable: "Student",
                        principalColumn: "StudentID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 1,
                column: "AppreciationName",
                value: " ممتاز");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 2,
                column: "AppreciationName",
                value: "جيد جدا");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 3,
                column: "AppreciationName",
                value: "جيد");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 4,
                column: "AppreciationName",
                value: "مقبول");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 5,
                column: "AppreciationName",
                value: "ضعيف");

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 1,
                column: "MinimumScore",
                value: 90m);

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "MaximumScore", "MinimumScore" },
                values: new object[] { 89m, 80m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "MaximumScore", "MinimumScore" },
                values: new object[] { 79m, 70m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "MaximumScore", "MinimumScore" },
                values: new object[] { 69m, 50m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "MaximumScore", "MinimumScore" },
                values: new object[] { 49m, 1m });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 16, "الأعلى", 19m, 16, 18, "الأعلى" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 65m, 5, "الطور", 35m, 26, 14, "البروج" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 96m, 1, "الجن", 4m, 69, 1, "الجن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 10, "الليل", 23m, 46, "الليل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 60m, 7, "العنكبوت", 40m, 63, 42, "فاطر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 4, "النبأ", 9m, 1, 28, "التكوير" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 69m, 7, "الحجرات", 31m, 67, 17, "الحجرات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 98m, 45, "النحل", 2m, 82, 61, "النحل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 48, "فصلت", 27m, 46, 48, "فصلت" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 39, "المائدة", 10m, 71, 96, "المائدة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 5, "مريم", 22m, 95, 5, "الناس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 60m, 97, "يونس", 40m, 94, 103, "يونس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 1, "الإخلاص", 27m, 1, 2, "الإخلاص" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 35, "الحج", 13m, 8, 63, "الحج" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 67m, 7, "السجدة", 33m, 99, 18, "السجدة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 5, "البقرة", 7m, 3, 3, "الحجرات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 7, "الحديد", 17m, 53, 6, "الشرح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 92m, 6, "سبأ", 8m, 38, 6, "الكافرون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 100m, 3, "الفيل", 0m, 46, 1, "الناس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 6, "الرعد", 28m, 25, 34, "الدخان" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 5, "التين", 23m, 43, 2, "الكافرون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 67m, 6, "سبأ", 33m, 71, 52, "سبأ" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 96m, 8, "المدثر", 4m, 28, 21, "المرسلات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 3, "العلق", 9m, 86, 10, "العلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 10, "البروج", 37m, 18, 9, "البلد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 3, "الروم", 5m, 54, "الماعون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 4, "الأنعام", 22m, 47, 10, "المزمل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 98m, 6, "الماعون", 2m, 94, 4, "الكافرون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 92m, 14, "الغاشية", 8m, 50, 14, "الغاشية" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 79m, 37, "الشورى", 21m, 26, 42, "الشورى" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 69m, 17, "البلد", 31m, 66, 18, "البلد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 97m, 7, "الطارق", 3m, 62, 16, "الطارق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 23, "يس", 5m, 2, 27, "يس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 70m, 5, "الأحقاف", 30m, 62, 8, "البينة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 7, "سبأ", 23m, 21, 11, "العاديات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 9, "الطارق", 24m, 33, 12, "الفجر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 62m, 1, "الفرقان", 38m, 10, 5, "الناس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 16, "الرحمن", 16m, 64, 58, "الرحمن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 1, "الكافرون", 7m, 34, 1, "الناس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 60m, 3, "التكاثر", 40m, 20, 5, "الماعون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 29, "المطففين", 16m, 28, 30, "المطففين" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 66m, 105, "الإسراء", 34m, 35, 108, "الإسراء" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 3, "النصر", 5m, 59, 5, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 2, "البينة", 17m, 61, 2, "المسد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 79m, 8, "القمر", 21m, 49, 9, "البلد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 99m, 7, "التغابن", 1m, 99, 13, "التغابن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 3, "البقرة", 15m, 39, 135, "طه" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 1, "الأنعام", 13m, 5, 1, "قريش" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 86m, 3, "الكافرون", 14m, 14, 2, "النصر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 74m, 1, "الحشر", 26m, 80, 13, "الممتحنة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 1, "الكافرون", 22m, 58, 4, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 64m, 7, "البروج", 36m, 30, 11, "البروج" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 70m, 35, "القمر", 30m, 75, 40, "القمر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 41, "غافر", 15m, 17, 62, "غافر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 2, "الجمعة", 15m, 64, 10, "التغابن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 75m, 24, "إبراهيم", 25m, 57, 50, "إبراهيم" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 71m, 8, "التحريم", 29m, 20, 13, "العلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 89m, 9, "الروم", 11m, 94, 19, "النازعات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 5, "التكاثر", 37m, 89, 5, "التكاثر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 3, "النصر", 28m, 10, 5, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 2, "الجاثية", 7m, 25, "نوح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 3, "النبأ", 13m, 88, 4, "الفيل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 64m, 26, "الرعد", 36m, 78, 42, "الرعد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 97m, 10, "نوح", 3m, 25, 19, "المزمل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 3, "التغابن", 15m, 37, 18, "التغابن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 64m, 10, "الرعد", 36m, 57, 54, "الذاريات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 7, "المعارج", 6m, 82, 27, "نوح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 3, "المدثر", 13m, 78, 4, "الطارق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 61m, 1, "غافر", 39m, 20, 25, "الملك" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 6, "الحجرات", 10m, 32, 7, "الضحى" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 60, "يوسف", 23m, 86, "يوسف" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 2, "المعارج", 15m, 35, 8, "الهمزة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 68m, 9, "الجمعة", 32m, 62, 3, "الطلاق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 86m, 6, "الفاتحة", 14m, 12, 7, "الفاتحة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 109, "الأنعام", 24m, 68, 126, "الأنعام" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 5, "المنافقون", 6m, 84, 27, "الجن" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 1, "الفيل", 6m, 92, 5, "الفيل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 5, "العاديات", 37m, 94, 2, "الفيل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 88m, 4, "المجادلة", 12m, 62, 4, "التين" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 82m, 57, "الزمر", 18m, 86, 64, "الزمر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, "ص", 28m, 67, 9, "النبأ" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 70m, 5, "النساء", 30m, 65, 53, "القمر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 4, "الذاريات", 24m, 33, 44, "الذاريات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 65m, 4, "المجادلة", 35m, 64, 4, "الطلاق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 80m, 10, "الإنشقاق", 20m, 100, 6, "الضحى" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 74m, 4, "القلم", 26m, 92, 19, "القلم" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 8, "القصص", 22m, 25, 28, "الذاريات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 7, "التحريم", 22m, 6, 12, "التحريم" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 97m, 19, "السجدة", 3m, 1, 19, "السجدة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 4, "القدر", 16m, 4, 5, "القدر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 4, "إبراهيم", 27m, 2, 2, "المزمل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 1, "الإخلاص", 19m, 78, 3, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 8, "المرسلات", 28m, 41, 18, "الغاشية" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 3, "القدر", 13m, 64, 2, "قريش" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 5, "يس", 17m, 26, 51, "غافر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 9, "القارعة", 17m, 46, 10, "القارعة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 3, "القمر", 24m, 88, 18, "المزمل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 3, "الكوثر", 16m, 16, 2, "الإخلاص" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 61m, 1, "الإخلاص", 39m, 6, 5, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 9, "الزمر", 23m, 54, 5, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 1, "التحريم", 37m, 83, 6, "النبأ" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 60m, 1, "الأعلى", 40m, 90, 3, "الكوثر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 9, "الحشر", 9m, 82, 4, "الشرح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 86m, 4, "البقرة", 14m, 85, 24, "الشورى" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 5, "الأنفال", 23m, 19, 5, "الروم" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 1, "الأحقاف", 28m, 3, 24, "الأحقاف" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 78m, 7, "يونس", 22m, 54, 43, "يونس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 69m, 2, "النازعات", 31m, 76, 8, "العاديات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 16, "الإنسان", 9m, 63, 29, "الإنسان" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 61m, 14, "نوح", 39m, 31, 21, "نوح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 61m, 16, "يس", 39m, 23, 76, "يس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 75m, 6, "المنافقون", 25m, 59, 1, "العلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 6, "الذاريات", 7m, 20, 2, "الليل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 19, "يونس", 27m, 52, 53, "يونس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 89m, 4, "العاديات", 11m, 22, 9, "العاديات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 5, "الدخان", 13m, 40, 25, "الدخان" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 5, "عبس", 19m, 16, 2, "العصر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 9, "الإنشقاق", 7m, 99, 2, "الماعون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 8, "الطور", 37m, 31, 40, "النازعات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 10, "الرعد", 15m, 74, 76, "الحجر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 80m, 7, "التغابن", 20m, 88, 10, "الطلاق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 65m, 9, "المنافقون", 35m, 82, 2, "النصر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 100m, 2, "يس", 0m, 17, 2, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 1, "المسد", 6m, 24, 2, "المسد" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 7, "الشمس", 16m, 15, 4, "الفيل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 66m, 6, "الصف", 34m, 12, 5, "الكافرون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 67m, 6, "الشرح", 33m, 49, 8, "الشرح" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 97m, 7, "ق", 3m, 99, 17, "الذاريات" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 98m, 2, "العاديات", 2m, 40, 3, "العصر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 88m, 3, "الزمر", 12m, 53, 1, "الزلزلة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 64m, 74, "المؤمنون", 36m, 46, 99, "المؤمنون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 76, "مريم", 10m, 16, 93, "مريم" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 82m, 38, "ق", 18m, 22, 41, "ق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 68m, 1, "الفلق", 32m, 67, 6, "الناس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 68m, 3, "الطلاق", 32m, 98, 2, "قريش" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 61m, 7, "الغاشية", 39m, 82, 4, "الهمزة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 4, "الماعون", 19m, 16, 7, "الماعون" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 6, "التكوير", 6m, 91, 22, "التكوير" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 117, "النساء", 7m, 32, 123, "النساء" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 3, "الصافات", 7m, 18, 3, "الفيل" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 203, "البقرة", 15m, 55, 255, "البقرة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 3, "قريش", 13m, 24, 3, "قريش" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 66m, 10, "الشمس", 34m, 51, 6, "البينة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 71m, 6, "التكوير", 29m, 80, 15, "الغاشية" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 6, "الليل", 27m, 53, 2, "العصر" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 3, "الحج", 10m, 3, 4, "الفلق" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 1, 100m, 98m, 5, "الملك", 2m, 98, 4, "الشمس" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 4, 100m, 63m, 5, "الرحمن", 37m, 76, 11, "الصف" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromNumber", "FromSurah", "Penalty", "StudentID", "ToNumber", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 4, "الفلق", 28m, 18, 5, "الفلق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(6493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7084));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7090));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7094));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7116));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7125));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7178));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7183));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7192));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7197));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7201));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7253));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7262));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7280));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7284));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7318));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7322));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7340));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7349));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7353));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7385));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7398));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7402));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7407));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7412));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7416));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7425));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7457));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7466));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7475));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7488));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7530));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7535));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7544));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7548));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7557));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7595));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7600));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7606));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7610));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7624));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7632));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7637));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7812));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7822));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7831));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7856));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 8, 9, 9, 24, 41, DateTimeKind.Local).AddTicks(7861));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 11, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 11, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 11, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                column: "date",
                value: new DateOnly(2025, 10, 21));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                column: "date",
                value: new DateOnly(2025, 10, 1));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 7, 31) });

            migrationBuilder.CreateIndex(
                name: "IX_DailyReviewMistakes_DailyMeorizationId",
                table: "DailyReviewMistakes",
                column: "DailyMeorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_DailyMeorizations_StudentID",
                table: "DailyMeorizations",
                column: "StudentID");

            migrationBuilder.AddForeignKey(
                name: "FK_DailyReviewMistakes_DailyMeorizations_DailyMeorizationId",
                table: "DailyReviewMistakes",
                column: "DailyMeorizationId",
                principalTable: "DailyMeorizations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyReviewMistakes_DailyMeorizations_DailyMeorizationId",
                table: "DailyReviewMistakes");

            migrationBuilder.DropTable(
                name: "DailyMeorizations");

            migrationBuilder.DropIndex(
                name: "IX_DailyReviewMistakes_DailyMeorizationId",
                table: "DailyReviewMistakes");

            migrationBuilder.DropColumn(
                name: "AppreciationID",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "BaseScore",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "FinalScore",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "FromNumber",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "FromSurah",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "Penalty",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "ToNumber",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "ToSurah",
                table: "Exam");

            migrationBuilder.DropColumn(
                name: "DailyMeorizationId",
                table: "DailyReviewMistakes");

            migrationBuilder.DropColumn(
                name: "BaseScore",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "FinalScore",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "FromSurah",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "Penalty",
                table: "DailyReview");

            migrationBuilder.DropColumn(
                name: "ToSurah",
                table: "DailyReview");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "DailyReviewMistakes",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "AppreciationID",
                table: "DailyReview",
                newName: "StudentGrade");

            migrationBuilder.AlterColumn<int>(
                name: "ManhajID",
                table: "Exam",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Exam",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "(sysutcdatetime())");

            migrationBuilder.AddColumn<string>(
                name: "StudentAppreciation",
                table: "Exam",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "StudentGrade",
                table: "Exam",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "Exam",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Appreciation",
                table: "DailyReview",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Surah",
                table: "DailyReview",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "GradesTypeID",
                table: "AppreciationAndGrades",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DailyMemorization",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentID = table.Column<int>(type: "int", nullable: false),
                    AppreciationID = table.Column<int>(type: "int", nullable: false),
                    AppreciationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FinalScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FromSurah = table.Column<int>(type: "int", nullable: false),
                    Penalty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StudentGrade = table.Column<int>(type: "int", nullable: false),
                    Surah = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToSurah = table.Column<int>(type: "int", nullable: false)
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
                name: "GradesType",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradesType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TeacherAttendance",
                columns: table => new
                {
                    TeacherAttendanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    RecordedBy = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", maxLength: 20, nullable: false)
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

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 1,
                column: "AppreciationName",
                value: "جهد ممتاز");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 2,
                column: "AppreciationName",
                value: "تقدم كبير");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 3,
                column: "AppreciationName",
                value: "عمل جيد");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 4,
                column: "AppreciationName",
                value: "أداء متوسط");

            migrationBuilder.UpdateData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 5,
                column: "AppreciationName",
                value: "يحتاج إلى تحسين");

            migrationBuilder.InsertData(
                table: "Appreciation",
                columns: new[] { "ID", "AppreciationName" },
                values: new object[,]
                {
                    { 6, "إنجاز متميز" },
                    { 7, "تحسن مستمر" },
                    { 8, "مجتهد" },
                    { 9, "انضباط رائع" },
                    { 10, "سلوك إيجابي" }
                });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "GradesTypeID", "MinimumScore" },
                values: new object[] { null, 95m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 94m, 90m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 89m, 80m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 79m, 70m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 69m, 60m });

            migrationBuilder.InsertData(
                table: "DailyMemorization",
                columns: new[] { "Id", "AppreciationID", "AppreciationName", "BaseScore", "Date", "FinalScore", "FromSurah", "Penalty", "StudentGrade", "StudentID", "Surah", "ToSurah" },
                values: new object[,]
                {
                    { 1, 3, "جيد", 100m, new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 79m, 243, 21m, 79, 45, "التوبة", 246 },
                    { 2, 3, "جيد", 100m, new DateTime(2025, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 288, 28m, 72, 64, "الأنعام", 290 },
                    { 3, 3, "جيد", 100m, new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 124, 23m, 77, 46, "آل عمران", 125 },
                    { 4, 1, "ممتاز", 100m, new DateTime(2025, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 306, 6m, 94, 72, "الأعراف", 308 },
                    { 5, 3, "جيد", 100m, new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 340, 23m, 77, 86, "المائدة", 341 },
                    { 6, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 233, 16m, 84, 100, "الأعراف", 236 },
                    { 7, 1, "ممتاز", 100m, new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 495, 6m, 94, 66, "التوبة", 497 },
                    { 8, 3, "جيد", 100m, new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 74m, 3, 26m, 74, 34, "النساء", 4 },
                    { 9, 1, "ممتاز", 100m, new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 242, 9m, 91, 66, "الأعراف", 244 },
                    { 10, 3, "جيد", 100m, new DateTime(2025, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 299, 28m, 72, 99, "البقرة", 300 },
                    { 11, 1, "ممتاز", 100m, new DateTime(2025, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 17, 9m, 91, 76, "الأنفال", 19 },
                    { 12, 3, "جيد", 100m, new DateTime(2025, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 338, 25m, 75, 87, "الأعراف", 339 },
                    { 13, 3, "جيد", 100m, new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 81, 28m, 72, 22, "التوبة", 83 },
                    { 14, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 85m, 463, 15m, 85, 48, "آل عمران", 465 },
                    { 15, 1, "ممتاز", 100m, new DateTime(2025, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 98m, 34, 2m, 98, 11, "البقرة", 37 },
                    { 16, 1, "ممتاز", 100m, new DateTime(2025, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 485, 1m, 99, 58, "البقرة", 488 },
                    { 17, 1, "ممتاز", 100m, new DateTime(2025, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 59, 6m, 94, 92, "الأعراف", 61 },
                    { 18, 1, "ممتاز", 100m, new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 212, 8m, 92, 30, "التوبة", 214 },
                    { 19, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 157, 19m, 81, 50, "التوبة", 160 },
                    { 20, 3, "جيد", 100m, new DateTime(2025, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 132, 22m, 78, 27, "الأنعام", 133 },
                    { 21, 1, "ممتاز", 100m, new DateTime(2025, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 205, 9m, 91, 75, "آل عمران", 206 },
                    { 22, 1, "ممتاز", 100m, new DateTime(2025, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 450, 10m, 90, 35, "البقرة", 451 },
                    { 23, 3, "جيد", 100m, new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 146, 25m, 75, 10, "الأنفال", 148 },
                    { 24, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 80m, 204, 20m, 80, 95, "الأعراف", 205 },
                    { 25, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 363, 11m, 89, 19, "الأعراف", 365 },
                    { 26, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 406, 18m, 82, 63, "النساء", 409 },
                    { 27, 1, "ممتاز", 100m, new DateTime(2025, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 447, 6m, 94, 56, "الأنعام", 450 },
                    { 28, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 71, 19m, 81, 7, "المائدة", 73 },
                    { 29, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 162, 11m, 89, 85, "المائدة", 163 },
                    { 30, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 103, 18m, 82, 30, "المائدة", 104 },
                    { 31, 3, "جيد", 100m, new DateTime(2025, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 312, 27m, 73, 46, "البقرة", 314 },
                    { 32, 2, "جيد جدًا", 100m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 125, 16m, 84, 48, "الأنفال", 127 },
                    { 33, 3, "جيد", 100m, new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 455, 25m, 75, 85, "الأنعام", 458 },
                    { 34, 1, "ممتاز", 100m, new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 486, 9m, 91, 27, "التوبة", 488 },
                    { 35, 1, "ممتاز", 100m, new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 19, 9m, 91, 50, "الأعراف", 20 },
                    { 36, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 94, 12m, 88, 75, "البقرة", 96 },
                    { 37, 3, "جيد", 100m, new DateTime(2025, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 323, 23m, 77, 78, "الأنعام", 325 },
                    { 38, 1, "ممتاز", 100m, new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 318, 8m, 92, 66, "آل عمران", 321 },
                    { 39, 1, "ممتاز", 100m, new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 98m, 351, 2m, 98, 46, "الأنفال", 354 },
                    { 40, 3, "جيد", 100m, new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 30, 23m, 77, 12, "البقرة", 33 },
                    { 41, 3, "جيد", 100m, new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 146, 24m, 76, 43, "النساء", 149 },
                    { 42, 3, "جيد", 100m, new DateTime(2025, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 79m, 474, 21m, 79, 80, "النساء", 476 },
                    { 43, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 196, 16m, 84, 1, "النساء", 197 },
                    { 44, 3, "جيد", 100m, new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 102, 25m, 75, 48, "آل عمران", 103 },
                    { 45, 1, "ممتاز", 100m, new DateTime(2025, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 187, 9m, 91, 97, "الأعراف", 190 },
                    { 46, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 183, 11m, 89, 60, "النساء", 186 },
                    { 47, 1, "ممتاز", 100m, new DateTime(2025, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 34, 4m, 96, 4, "البقرة", 35 },
                    { 48, 1, "ممتاز", 100m, new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 440, 1m, 99, 80, "آل عمران", 441 },
                    { 49, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 24, 11m, 89, 53, "آل عمران", 27 },
                    { 50, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 307, 12m, 88, 99, "المائدة", 310 },
                    { 51, 1, "ممتاز", 100m, new DateTime(2025, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 101, 4m, 96, 76, "النساء", 104 },
                    { 52, 1, "ممتاز", 100m, new DateTime(2025, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 276, 9m, 91, 3, "البقرة", 279 },
                    { 53, 1, "ممتاز", 100m, new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 93m, 411, 7m, 93, 63, "التوبة", 412 },
                    { 54, 1, "ممتاز", 100m, new DateTime(2025, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 135, 10m, 90, 51, "الأنفال", 136 },
                    { 55, 3, "جيد", 100m, new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 267, 22m, 78, 96, "البقرة", 269 },
                    { 56, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 306, 11m, 89, 9, "النساء", 307 },
                    { 57, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 491, 19m, 81, 3, "آل عمران", 494 },
                    { 58, 3, "جيد", 100m, new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 498, 22m, 78, 28, "آل عمران", 500 },
                    { 59, 3, "جيد", 100m, new DateTime(2025, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 188, 27m, 73, 47, "الأنعام", 190 },
                    { 60, 1, "ممتاز", 100m, new DateTime(2025, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 426, 10m, 90, 65, "الأعراف", 427 },
                    { 61, 1, "ممتاز", 100m, new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 97m, 415, 3m, 97, 79, "البقرة", 418 },
                    { 62, 2, "جيد جدًا", 100m, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 428, 16m, 84, 31, "الأنعام", 430 },
                    { 63, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 83m, 164, 17m, 83, 73, "المائدة", 165 },
                    { 64, 3, "جيد", 100m, new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 51, 27m, 73, 84, "التوبة", 53 },
                    { 65, 3, "جيد", 100m, new DateTime(2025, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 279, 23m, 77, 64, "النساء", 281 },
                    { 66, 3, "جيد", 100m, new DateTime(2025, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 480, 28m, 72, 86, "البقرة", 481 },
                    { 67, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 85m, 435, 15m, 85, 1, "آل عمران", 436 },
                    { 68, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 408, 18m, 82, 98, "التوبة", 409 },
                    { 69, 3, "جيد", 100m, new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 40, 24m, 76, 5, "آل عمران", 41 },
                    { 70, 3, "جيد", 100m, new DateTime(2025, 8, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 70m, 161, 30m, 70, 32, "البقرة", 162 },
                    { 71, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 273, 11m, 89, 61, "الأنعام", 276 },
                    { 72, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 87m, 360, 13m, 87, 19, "البقرة", 361 },
                    { 73, 1, "ممتاز", 100m, new DateTime(2025, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 32, 10m, 90, 70, "الأنعام", 33 },
                    { 74, 3, "جيد", 100m, new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 14, 25m, 75, 20, "النساء", 15 },
                    { 75, 3, "جيد", 100m, new DateTime(2025, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 410, 28m, 72, 100, "آل عمران", 412 },
                    { 76, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 228, 18m, 82, 73, "آل عمران", 230 },
                    { 77, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 225, 12m, 88, 94, "التوبة", 227 },
                    { 78, 1, "ممتاز", 100m, new DateTime(2025, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 471, 5m, 95, 20, "الأنفال", 473 },
                    { 79, 1, "ممتاز", 100m, new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 97m, 34, 3m, 97, 92, "الأعراف", 35 },
                    { 80, 1, "ممتاز", 100m, new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 415, 8m, 92, 19, "النساء", 418 },
                    { 81, 3, "جيد", 100m, new DateTime(2025, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 213, 28m, 72, 57, "المائدة", 215 },
                    { 82, 3, "جيد", 100m, new DateTime(2025, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 74m, 196, 26m, 74, 51, "التوبة", 197 },
                    { 83, 3, "جيد", 100m, new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 147, 22m, 78, 4, "آل عمران", 150 },
                    { 84, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 87m, 352, 13m, 87, 30, "المائدة", 354 },
                    { 85, 1, "ممتاز", 100m, new DateTime(2025, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 318, 0m, 100, 90, "الأعراف", 321 },
                    { 86, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 385, 11m, 89, 35, "الأنعام", 388 },
                    { 87, 3, "جيد", 100m, new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 217, 24m, 76, 21, "الأنفال", 218 },
                    { 88, 3, "جيد", 100m, new DateTime(2025, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 221, 22m, 78, 98, "الأعراف", 224 },
                    { 89, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 73, 16m, 84, 60, "المائدة", 75 },
                    { 90, 1, "ممتاز", 100m, new DateTime(2025, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 299, 1m, 99, 66, "الأنفال", 302 },
                    { 91, 3, "جيد", 100m, new DateTime(2025, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 432, 27m, 73, 33, "التوبة", 435 },
                    { 92, 1, "ممتاز", 100m, new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 97m, 390, 3m, 97, 28, "التوبة", 392 },
                    { 93, 2, "جيد جدًا", 100m, new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 384, 14m, 86, 80, "الأنفال", 387 },
                    { 94, 1, "ممتاز", 100m, new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 93, 5m, 95, 53, "النساء", 95 },
                    { 95, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 169, 14m, 86, 67, "البقرة", 170 },
                    { 96, 1, "ممتاز", 100m, new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 367, 6m, 94, 47, "البقرة", 370 },
                    { 97, 3, "جيد", 100m, new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 72m, 425, 28m, 72, 1, "التوبة", 427 },
                    { 98, 3, "جيد", 100m, new DateTime(2025, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 61, 24m, 76, 53, "الأعراف", 64 },
                    { 99, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 83m, 380, 17m, 83, 13, "النساء", 382 },
                    { 100, 1, "ممتاز", 100m, new DateTime(2025, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 349, 0m, 100, 15, "التوبة", 352 },
                    { 101, 1, "ممتاز", 100m, new DateTime(2025, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 291, 4m, 96, 38, "الأعراف", 293 },
                    { 102, 3, "جيد", 100m, new DateTime(2025, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 364, 24m, 76, 96, "النساء", 365 },
                    { 103, 1, "ممتاز", 100m, new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 24, 4m, 96, 43, "المائدة", 26 },
                    { 104, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 83m, 416, 17m, 83, 71, "الأعراف", 418 },
                    { 105, 1, "ممتاز", 100m, new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 220, 8m, 92, 10, "البقرة", 221 },
                    { 106, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 385, 19m, 81, 85, "النساء", 387 },
                    { 107, 1, "ممتاز", 100m, new DateTime(2025, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 97, 1m, 99, 44, "التوبة", 100 },
                    { 108, 1, "ممتاز", 100m, new DateTime(2025, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 345, 0m, 100, 5, "الأنعام", 346 },
                    { 109, 3, "جيد", 100m, new DateTime(2025, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 195, 25m, 75, 93, "التوبة", 197 },
                    { 110, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 245, 14m, 86, 55, "الأعراف", 246 },
                    { 111, 3, "جيد", 100m, new DateTime(2025, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 11, 25m, 75, 82, "الأعراف", 13 },
                    { 112, 1, "ممتاز", 100m, new DateTime(2025, 7, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 439, 4m, 96, 66, "المائدة", 442 },
                    { 113, 3, "جيد", 100m, new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 78m, 183, 22m, 78, 75, "التوبة", 185 },
                    { 114, 1, "ممتاز", 100m, new DateTime(2025, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 451, 0m, 100, 92, "البقرة", 454 },
                    { 115, 1, "ممتاز", 100m, new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 191, 10m, 90, 44, "التوبة", 194 },
                    { 116, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 371, 19m, 81, 94, "الأنعام", 372 },
                    { 117, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 413, 14m, 86, 2, "النساء", 414 },
                    { 118, 3, "جيد", 100m, new DateTime(2025, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 197, 23m, 77, 68, "آل عمران", 200 },
                    { 119, 1, "ممتاز", 100m, new DateTime(2025, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 154, 1m, 99, 18, "التوبة", 157 },
                    { 120, 1, "ممتاز", 100m, new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 483, 5m, 95, 70, "المائدة", 486 },
                    { 121, 3, "جيد", 100m, new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 70m, 184, 30m, 70, 54, "الأنفال", 185 },
                    { 122, 1, "ممتاز", 100m, new DateTime(2025, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 93m, 237, 7m, 93, 27, "البقرة", 239 },
                    { 123, 2, "جيد جدًا", 100m, new DateTime(2025, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 80m, 347, 20m, 80, 31, "الأنعام", 349 },
                    { 124, 1, "ممتاز", 100m, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 34, 5m, 95, 68, "آل عمران", 36 },
                    { 125, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 46, 11m, 89, 96, "التوبة", 49 },
                    { 126, 1, "ممتاز", 100m, new DateTime(2025, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 360, 6m, 94, 64, "النساء", 363 },
                    { 127, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 459, 18m, 82, 95, "الأنفال", 460 },
                    { 128, 1, "ممتاز", 100m, new DateTime(2025, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 434, 4m, 96, 5, "الأعراف", 436 },
                    { 129, 1, "ممتاز", 100m, new DateTime(2025, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 456, 6m, 94, 23, "الأنعام", 457 },
                    { 130, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 223, 14m, 86, 36, "المائدة", 226 },
                    { 131, 3, "جيد", 100m, new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 71m, 130, 29m, 71, 100, "آل عمران", 132 },
                    { 132, 1, "ممتاز", 100m, new DateTime(2025, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 472, 6m, 94, 12, "الأنفال", 475 },
                    { 133, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 207, 16m, 84, 16, "الأنعام", 209 },
                    { 134, 3, "جيد", 100m, new DateTime(2025, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 360, 25m, 75, 14, "التوبة", 363 },
                    { 135, 3, "جيد", 100m, new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 79m, 36, 21m, 79, 56, "الأنعام", 38 },
                    { 136, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 36, 18m, 82, 84, "الأنفال", 38 },
                    { 137, 1, "ممتاز", 100m, new DateTime(2025, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 263, 10m, 90, 67, "الأنعام", 264 },
                    { 138, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 83m, 239, 17m, 83, 15, "الأنعام", 242 },
                    { 139, 3, "جيد", 100m, new DateTime(2025, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 370, 27m, 73, 67, "التوبة", 372 },
                    { 140, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 36, 12m, 88, 50, "آل عمران", 38 },
                    { 141, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 26, 11m, 89, 83, "النساء", 27 },
                    { 142, 1, "ممتاز", 100m, new DateTime(2025, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 184, 8m, 92, 41, "البقرة", 187 },
                    { 143, 1, "ممتاز", 100m, new DateTime(2025, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 374, 0m, 100, 84, "الأنعام", 376 },
                    { 144, 3, "جيد", 100m, new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 71m, 180, 29m, 71, 64, "الأعراف", 181 },
                    { 145, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 316, 12m, 88, 12, "المائدة", 317 },
                    { 146, 1, "ممتاز", 100m, new DateTime(2025, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 99m, 147, 1m, 99, 80, "التوبة", 150 },
                    { 147, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 82m, 14, 18m, 82, 33, "الأنفال", 17 },
                    { 148, 3, "جيد", 100m, new DateTime(2025, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 70m, 459, 30m, 70, 92, "النساء", 461 },
                    { 149, 3, "جيد", 100m, new DateTime(2025, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 351, 27m, 73, 66, "البقرة", 354 },
                    { 150, 1, "ممتاز", 100m, new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 45, 6m, 94, 30, "التوبة", 46 },
                    { 151, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 83m, 451, 17m, 83, 89, "البقرة", 453 },
                    { 152, 1, "ممتاز", 100m, new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 96m, 435, 4m, 96, 15, "النساء", 438 },
                    { 153, 2, "جيد جدًا", 100m, new DateTime(2025, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 81m, 464, 19m, 81, 88, "التوبة", 466 },
                    { 154, 1, "ممتاز", 100m, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 154, 5m, 95, 95, "التوبة", 157 },
                    { 155, 3, "جيد", 100m, new DateTime(2025, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 74m, 33, 26m, 74, 26, "الأعراف", 35 },
                    { 156, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 85m, 110, 15m, 85, 56, "الأنفال", 112 },
                    { 157, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 80m, 335, 20m, 80, 34, "البقرة", 336 },
                    { 158, 1, "ممتاز", 100m, new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 173, 9m, 91, 37, "النساء", 174 },
                    { 159, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 7, 12m, 88, 24, "آل عمران", 8 },
                    { 160, 1, "ممتاز", 100m, new DateTime(2025, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 156, 5m, 95, 28, "التوبة", 159 },
                    { 161, 3, "جيد", 100m, new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 71m, 422, 29m, 71, 80, "النساء", 424 },
                    { 162, 1, "ممتاز", 100m, new DateTime(2025, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 208, 10m, 90, 23, "آل عمران", 211 },
                    { 163, 1, "ممتاز", 100m, new DateTime(2025, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 208, 5m, 95, 42, "المائدة", 209 },
                    { 164, 3, "جيد", 100m, new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 77m, 38, 23m, 77, 88, "الأنفال", 39 },
                    { 165, 3, "جيد", 100m, new DateTime(2025, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 79m, 79, 21m, 79, 40, "البقرة", 80 },
                    { 166, 1, "ممتاز", 100m, new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 98m, 262, 2m, 98, 44, "التوبة", 263 },
                    { 167, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 359, 14m, 86, 48, "البقرة", 361 },
                    { 168, 1, "ممتاز", 100m, new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 91m, 281, 9m, 91, 38, "الأنعام", 282 },
                    { 169, 1, "ممتاز", 100m, new DateTime(2025, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 302, 5m, 95, 77, "الأنفال", 304 },
                    { 170, 3, "جيد", 100m, new DateTime(2025, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 75m, 211, 25m, 75, 45, "الأنعام", 213 },
                    { 171, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 204, 14m, 86, 22, "آل عمران", 206 },
                    { 172, 3, "جيد", 100m, new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 233, 27m, 73, 3, "المائدة", 236 },
                    { 173, 3, "جيد", 100m, new DateTime(2025, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 71m, 197, 29m, 71, 48, "الأنعام", 199 },
                    { 174, 3, "جيد", 100m, new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 76m, 37, 24m, 76, 35, "الأنعام", 38 },
                    { 175, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 84m, 5, 16m, 84, 90, "النساء", 8 },
                    { 176, 1, "ممتاز", 100m, new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 430, 10m, 90, 22, "البقرة", 432 },
                    { 177, 1, "ممتاز", 100m, new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 493, 8m, 92, 93, "التوبة", 494 },
                    { 178, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 303, 12m, 88, 86, "النساء", 305 },
                    { 179, 1, "ممتاز", 100m, new DateTime(2025, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 97m, 268, 3m, 97, 48, "المائدة", 270 },
                    { 180, 1, "ممتاز", 100m, new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 93m, 244, 7m, 93, 48, "المائدة", 247 },
                    { 181, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 87m, 428, 13m, 87, 21, "آل عمران", 429 },
                    { 182, 3, "جيد", 100m, new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 70m, 176, 30m, 70, 2, "البقرة", 178 },
                    { 183, 1, "ممتاز", 100m, new DateTime(2025, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 92m, 21, 8m, 92, 8, "البقرة", 24 },
                    { 184, 1, "ممتاز", 100m, new DateTime(2025, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 224, 0m, 100, 44, "الأنفال", 226 },
                    { 185, 2, "جيد جدًا", 100m, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 87m, 431, 13m, 87, 73, "النساء", 432 },
                    { 186, 1, "ممتاز", 100m, new DateTime(2025, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 225, 0m, 100, 97, "المائدة", 226 },
                    { 187, 3, "جيد", 100m, new DateTime(2025, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 46, 27m, 73, 53, "الأنعام", 48 },
                    { 188, 2, "جيد جدًا", 100m, new DateTime(2025, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 36, 14m, 86, 14, "البقرة", 37 },
                    { 189, 1, "ممتاز", 100m, new DateTime(2025, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 136, 0m, 100, 61, "آل عمران", 138 },
                    { 190, 2, "جيد جدًا", 100m, new DateTime(2025, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 86m, 484, 14m, 86, 43, "الأعراف", 487 },
                    { 191, 3, "جيد", 100m, new DateTime(2025, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 74m, 69, 26m, 74, 30, "التوبة", 72 },
                    { 192, 1, "ممتاز", 100m, new DateTime(2025, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 291, 10m, 90, 11, "التوبة", 293 },
                    { 193, 3, "جيد", 100m, new DateTime(2025, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 73m, 418, 27m, 73, 33, "النساء", 421 },
                    { 194, 2, "جيد جدًا", 100m, new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 88m, 23, 12m, 88, 16, "المائدة", 26 },
                    { 195, 3, "جيد", 100m, new DateTime(2025, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 79m, 294, 21m, 79, 8, "النساء", 296 },
                    { 196, 1, "ممتاز", 100m, new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 100m, 347, 0m, 100, 60, "الأنفال", 349 },
                    { 197, 2, "جيد جدًا", 100m, new DateTime(2025, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 89m, 15, 11m, 89, 18, "البقرة", 16 },
                    { 198, 1, "ممتاز", 100m, new DateTime(2025, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 90m, 270, 10m, 90, 66, "المائدة", 273 },
                    { 199, 1, "ممتاز", 100m, new DateTime(2025, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 95m, 99, 5m, 95, 86, "التوبة", 101 },
                    { 200, 1, "ممتاز", 100m, new DateTime(2025, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 94m, 129, 6m, 94, 5, "المائدة", 132 }
                });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 198, 72, 6, "الأنفال", 199 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 63, 85, 95, "النساء", 64 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 133, 80, 87, "النساء", 137 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah" },
                values: new object[] { "جيد", 13, 86, 42, "الفاتحة" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 91, 98, 2, "آل عمران", 93 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 121, 89, 40, "المائدة", 122 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 135, 100, 6, "البقرة", 139 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 152, 83, 28, "التوبة", 156 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 73, 82, 62, "الأنعام", 77 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 100, 74, 50, "الأنفال", 105 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 185, 82, 38, "الأعراف", 187 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 4, 98, 78, "التوبة", 6 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 98, 77, 6, "البقرة", 101 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 113, 89, 37, "الفاتحة", 115 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 1, 98, 57, "التوبة", 4 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 186, 91, 62, "النساء", 188 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 137, 87, 60, "المائدة", 140 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 185, 86, 25, "النساء", 189 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 21, 90, 49, "النساء", 23 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 127, 89, 64, "الأنفال", 131 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 142, 86, 20, "التوبة", 143 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 8, 73, 85, "المائدة", 11 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 12, 75, 43, "الأعراف", 16 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 190, 82, 75, "البقرة", 191 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 158, 88, 74, "الأنعام", 160 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah" },
                values: new object[] { "جيد", 1, 70, 56, "الأنفال" });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 59, 93, 21, "التوبة", 62 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 53, 87, 7, "الفاتحة", 54 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 55, 77, 76, "الأنعام", 58 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 74, 80, 35, "الأعراف", 75 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 151, 88, 94, "التوبة", 155 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 170, 73, 33, "الأنفال", 174 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 57, 93, 82, "المائدة", 58 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 95, 81, 90, "النساء", 99 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 45, 96, 70, "آل عمران", 46 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 98, 97, 26, "الأنعام", 100 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 195, 70, 62, "المائدة", 200 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 153, 73, 12, "التوبة", 158 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 150, 86, 78, "البقرة", 151 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 131, 78, 87, "آل عمران", 133 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 124, 93, 36, "الأنعام", 128 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 175, 100, 21, "المائدة", 178 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 4, 79, 23, "آل عمران", 6 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 3, 96, 100, "البقرة", 8 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 150, 71, 54, "الفاتحة", 151 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 153, 86, 85, "المائدة", 158 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 116, 75, 29, "آل عمران", 119 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 120, 94, 53, "الفاتحة", 121 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 13, 87, 81, "الأعراف", 16 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 37, 75, 40, "الأعراف", 41 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 114, 77, 90, "الأنعام", 115 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 38, 74, 73, "الأعراف", 39 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 76, 88, 70, "النساء", 79 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 80, 84, 75, "الأعراف", 82 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 24, 91, 79, "الفاتحة", 27 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 67, 91, 83, "آل عمران", 69 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 91, 99, 77, "آل عمران", 92 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 149, 81, 27, "التوبة", 154 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 110, 95, 25, "الأنعام", 114 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 69, 71, 100, "آل عمران", 70 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 33, 89, "آل عمران", 38 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 197, 72, 34, "آل عمران", 201 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 64, 89, 72, "الأنعام", 65 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 164, 95, 44, "البقرة", 168 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 4, 94, 5, "الأعراف", 8 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 2, 92, 25, "النساء", 3 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 186, 77, 73, "الأعراف", 188 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 177, 72, 75, "الأنعام", 181 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 32, 78, 80, "آل عمران", 33 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 75, 89, 1, "الفاتحة", 79 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "Surah", "ToNumber" },
                values: new object[] { "جيد", 84, 89, "الأعراف", 88 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 45, 98, 9, "الفاتحة", 47 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 22, 87, 66, "المائدة", 24 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 175, 70, 59, "النساء", 178 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 184, 90, 44, "التوبة", 187 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 1, 79, 83, "التوبة", 2 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 21, 83, 71, "النساء", 26 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 46, 90, 44, "المائدة", 51 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 14, 83, 14, "المائدة", 19 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 120, 76, 43, "المائدة", 124 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "Appreciation", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 72, 37, "آل عمران", 14 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 164, 89, 66, "البقرة", 167 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 189, 87, 96, "الفاتحة", 190 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 103, 92, 77, "الأنعام", 108 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 196, 85, 12, "النساء", 197 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 116, 94, 52, "التوبة", 120 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 107, 96, 16, "الأنعام", 108 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 171, 79, 52, "الفاتحة", 172 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 170, 77, 56, "الأنفال", 173 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 78, 91, 16, "البقرة", 81 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 25, 81, 33, "البقرة", 29 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 113, 70, 23, "الفاتحة", 117 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 115, 77, 85, "المائدة", 117 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 14, 92, 42, "آل عمران", 17 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 31, 75, 71, "الأنفال", 36 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 158, 84, 84, "البقرة", 161 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 67, 95, 34, "آل عمران", 69 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 166, 84, 15, "الفاتحة", 167 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 113, 86, 57, "التوبة", 117 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 167, 80, 71, "التوبة", 172 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 87, 90, 7, "الأعراف", 91 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 73, 80, 24, "الأنفال", 75 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 68, 81, 61, "الأنعام", 72 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 39, 71, 97, "البقرة", 41 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 177, 70, 3, "المائدة", 179 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 198, 77, 68, "الأعراف", 200 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 73, 91, 93, "البقرة", 74 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 1, 83, 58, "الأنعام", 4 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 30, 79, 60, "الفاتحة", 32 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 71, 89, 20, "الأنفال", 72 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 5, 78, 2, "آل عمران", 10 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 58, 94, 3, "الأنعام", 63 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 103, 95, 81, "الفاتحة", 104 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 170, 78, 77, "المائدة", 173 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 111, 73, 5, "الأنعام", 112 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 17, 84, 54, "الأنفال", 21 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 191, 85, 36, "النساء", 195 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 55, 91, 78, "الأعراف", 56 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 54, 90, 74, "الفاتحة", 55 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 92, 89, 8, "الأعراف", 94 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 175, 89, 71, "الأنفال", 177 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 116, 85, 90, "الأنعام", 120 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 86, 80, 25, "المائدة", 89 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 184, 76, 31, "البقرة", 189 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 113, 80, 1, "آل عمران", 117 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 171, 77, 10, "التوبة", 173 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 185, 93, 36, "الأنفال", 186 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 29, 71, 87, "الأعراف", 32 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 183, 80, 30, "الأعراف", 184 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 81, 99, 11, "المائدة", 84 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 14, 85, 40, "النساء", 15 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 119, 98, 40, "الأنعام", 124 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 165, 100, 93, "الأعراف", 166 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 12, 89, 92, "الأنعام", 16 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 189, 70, 87, "الفاتحة", 192 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 91, 91, 98, "الأنعام", 95 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 189, 83, 74, "النساء", 191 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 102, 82, 7, "الأعراف", 104 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 124, 78, 25, "آل عمران", 128 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 106, 98, 93, "البقرة", 108 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 51, 98, 8, "آل عمران", 55 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 151, 85, 20, "آل عمران", 155 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 94, 100, 27, "النساء", 98 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد", 166, 100, 93, "المائدة", 168 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "جيد جدًا", 38, 88, 80, "الأنعام", 41 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 160, 85, 5, "التوبة", 165 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "ممتاز", 177, 80, 53, "النساء", 179 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 115, 78, 29, "التوبة", 118 });

            migrationBuilder.UpdateData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "Appreciation", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[] { "مقبول", 179, 78, 94, "الفاتحة", 181 });

            migrationBuilder.InsertData(
                table: "DailyReview",
                columns: new[] { "Id", "Appreciation", "Date", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[,]
                {
                    { 34, "جيد", new DateOnly(2025, 9, 29), 81, 81, 96, "المائدة", 85 },
                    { 151, "جيد جدًا", new DateOnly(2025, 6, 4), 116, 75, 27, "الأعراف", 120 },
                    { 152, "ممتاز", new DateOnly(2025, 6, 3), 41, 85, 72, "النساء", 46 },
                    { 153, "جيد جدًا", new DateOnly(2025, 6, 2), 109, 85, 23, "البقرة", 112 },
                    { 154, "ممتاز", new DateOnly(2025, 6, 1), 97, 73, 91, "المائدة", 101 },
                    { 155, "مقبول", new DateOnly(2025, 5, 31), 85, 97, 19, "الأنعام", 90 },
                    { 156, "جيد", new DateOnly(2025, 5, 30), 72, 100, 72, "الفاتحة", 76 },
                    { 157, "جيد", new DateOnly(2025, 5, 29), 86, 84, 73, "الفاتحة", 88 },
                    { 158, "جيد", new DateOnly(2025, 5, 28), 93, 89, 26, "الأنفال", 97 },
                    { 159, "ممتاز", new DateOnly(2025, 5, 27), 79, 98, 56, "المائدة", 81 },
                    { 160, "جيد جدًا", new DateOnly(2025, 5, 26), 62, 85, 48, "الأعراف", 66 },
                    { 161, "مقبول", new DateOnly(2025, 5, 25), 75, 88, 21, "النساء", 80 },
                    { 162, "مقبول", new DateOnly(2025, 5, 24), 134, 77, 8, "الأنفال", 139 },
                    { 163, "جيد", new DateOnly(2025, 5, 23), 180, 97, 83, "الأنعام", 183 },
                    { 164, "ممتاز", new DateOnly(2025, 5, 22), 179, 89, 94, "التوبة", 180 },
                    { 165, "جيد جدًا", new DateOnly(2025, 5, 21), 26, 75, 56, "البقرة", 31 },
                    { 166, "ممتاز", new DateOnly(2025, 5, 20), 145, 85, 99, "الفاتحة", 148 },
                    { 167, "جيد جدًا", new DateOnly(2025, 5, 19), 145, 76, 95, "آل عمران", 146 },
                    { 168, "جيد جدًا", new DateOnly(2025, 5, 18), 48, 73, 26, "البقرة", 50 },
                    { 169, "ممتاز", new DateOnly(2025, 5, 17), 104, 79, 96, "آل عمران", 108 },
                    { 170, "جيد", new DateOnly(2025, 5, 16), 28, 72, 99, "المائدة", 30 },
                    { 171, "جيد جدًا", new DateOnly(2025, 5, 15), 23, 88, 24, "النساء", 26 },
                    { 172, "جيد", new DateOnly(2025, 5, 14), 72, 83, 35, "الفاتحة", 73 },
                    { 173, "ممتاز", new DateOnly(2025, 5, 13), 1, 90, 26, "آل عمران", 6 },
                    { 174, "مقبول", new DateOnly(2025, 5, 12), 196, 87, 48, "الفاتحة", 201 },
                    { 175, "ممتاز", new DateOnly(2025, 5, 11), 62, 86, 25, "الأنعام", 65 },
                    { 176, "جيد", new DateOnly(2025, 5, 10), 127, 74, 27, "المائدة", 132 },
                    { 177, "مقبول", new DateOnly(2025, 5, 9), 66, 87, 90, "النساء", 69 },
                    { 178, "مقبول", new DateOnly(2025, 5, 8), 103, 86, 15, "الأنعام", 104 },
                    { 179, "جيد", new DateOnly(2025, 5, 7), 175, 91, 40, "البقرة", 180 },
                    { 180, "جيد جدًا", new DateOnly(2025, 5, 6), 190, 93, 28, "آل عمران", 194 },
                    { 181, "مقبول", new DateOnly(2025, 5, 5), 160, 89, 78, "النساء", 162 },
                    { 182, "مقبول", new DateOnly(2025, 5, 4), 123, 75, 20, "الأنعام", 125 },
                    { 183, "مقبول", new DateOnly(2025, 5, 3), 150, 96, 99, "الفاتحة", 155 },
                    { 184, "مقبول", new DateOnly(2025, 5, 2), 63, 96, 78, "آل عمران", 68 },
                    { 185, "جيد", new DateOnly(2025, 5, 1), 88, 97, 65, "الأعراف", 92 },
                    { 186, "مقبول", new DateOnly(2025, 4, 30), 69, 100, 1, "البقرة", 73 },
                    { 187, "مقبول", new DateOnly(2025, 4, 29), 48, 96, 39, "الفاتحة", 51 },
                    { 188, "جيد جدًا", new DateOnly(2025, 4, 28), 169, 84, 88, "المائدة", 170 },
                    { 189, "جيد", new DateOnly(2025, 4, 27), 159, 86, 98, "آل عمران", 160 },
                    { 190, "مقبول", new DateOnly(2025, 4, 26), 140, 77, 17, "البقرة", 145 },
                    { 191, "ممتاز", new DateOnly(2025, 4, 25), 53, 82, 8, "البقرة", 55 },
                    { 192, "ممتاز", new DateOnly(2025, 4, 24), 76, 71, 18, "آل عمران", 81 },
                    { 193, "ممتاز", new DateOnly(2025, 4, 23), 147, 96, 37, "آل عمران", 150 },
                    { 194, "ممتاز", new DateOnly(2025, 4, 22), 4, 83, 100, "المائدة", 9 },
                    { 195, "جيد جدًا", new DateOnly(2025, 4, 21), 167, 84, 72, "المائدة", 172 },
                    { 196, "جيد", new DateOnly(2025, 4, 20), 181, 94, 96, "المائدة", 182 },
                    { 197, "مقبول", new DateOnly(2025, 4, 19), 80, 87, 60, "الأنعام", 83 },
                    { 198, "جيد جدًا", new DateOnly(2025, 4, 18), 156, 70, 45, "آل عمران", 158 },
                    { 199, "ممتاز", new DateOnly(2025, 4, 17), 199, 97, 10, "المائدة", 200 },
                    { 200, "جيد جدًا", new DateOnly(2025, 4, 16), 157, 81, 23, "المائدة", 161 }
                });

            migrationBuilder.InsertData(
                table: "GradesType",
                columns: new[] { "ID", "TypeName" },
                values: new object[,]
                {
                    { 1, "ممتاز" },
                    { 2, "جيد جدًا" },
                    { 3, "جيد" },
                    { 4, "متوسط" },
                    { 5, "ضعيف" },
                    { 6, "راسب" },
                    { 7, "متميز" },
                    { 8, "مرضي" },
                    { 9, "يحتاج تحسين" },
                    { 10, "غير مكتمل" }
                });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1858));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1912));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1934));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1938));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1942));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1946));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1962));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1970));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1993));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2004));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2008));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2012));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2016));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2063));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2071));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2080));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2092));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2110));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2142));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2193));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2197));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2200));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2204));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2208));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2212));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2216));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2279));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2291));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2295));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2328));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2332));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2340));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2343));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2351));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2363));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2384));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2396));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2400));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2404));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2427));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2431));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2466));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2470));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2474));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2478));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2486));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2489));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2509));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2513));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2517));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                column: "date",
                value: new DateOnly(2025, 10, 18));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                column: "date",
                value: new DateOnly(2025, 9, 28));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 7, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 7, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 7, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 7, 28) });

            migrationBuilder.InsertData(
                table: "TeacherAttendance",
                columns: new[] { "TeacherAttendanceID", "Date", "RecordedBy", "Status", "TeacherID" },
                values: new object[,]
                {
                    { 1, new DateOnly(2025, 11, 4), 1, 3, 1 },
                    { 2, new DateOnly(2025, 11, 3), 3, 1, 2 },
                    { 3, new DateOnly(2025, 11, 2), 2, 3, 3 },
                    { 4, new DateOnly(2025, 11, 1), 1, 3, 4 },
                    { 5, new DateOnly(2025, 10, 31), 6, 3, 5 },
                    { 6, new DateOnly(2025, 10, 30), 7, 1, 6 },
                    { 7, new DateOnly(2025, 10, 29), 1, 2, 7 },
                    { 8, new DateOnly(2025, 10, 28), 1, 3, 8 },
                    { 9, new DateOnly(2025, 10, 27), 1, 3, 9 },
                    { 10, new DateOnly(2025, 10, 26), 9, 2, 10 },
                    { 11, new DateOnly(2025, 10, 25), 6, 2, 11 },
                    { 12, new DateOnly(2025, 10, 24), 3, 1, 12 },
                    { 13, new DateOnly(2025, 10, 23), 9, 1, 13 },
                    { 14, new DateOnly(2025, 10, 22), 9, 3, 14 },
                    { 15, new DateOnly(2025, 10, 21), 9, 3, 15 },
                    { 16, new DateOnly(2025, 10, 20), 8, 3, 16 },
                    { 17, new DateOnly(2025, 10, 19), 8, 3, 17 },
                    { 18, new DateOnly(2025, 10, 18), 5, 3, 18 },
                    { 19, new DateOnly(2025, 10, 17), 10, 2, 19 },
                    { 20, new DateOnly(2025, 10, 16), 2, 1, 20 },
                    { 21, new DateOnly(2025, 10, 15), 8, 1, 21 },
                    { 22, new DateOnly(2025, 10, 14), 4, 1, 22 },
                    { 23, new DateOnly(2025, 10, 13), 2, 1, 23 },
                    { 24, new DateOnly(2025, 10, 12), 7, 1, 24 },
                    { 25, new DateOnly(2025, 10, 11), 7, 1, 25 },
                    { 26, new DateOnly(2025, 10, 10), 6, 3, 26 },
                    { 27, new DateOnly(2025, 10, 9), 7, 1, 27 },
                    { 28, new DateOnly(2025, 10, 8), 4, 3, 28 },
                    { 29, new DateOnly(2025, 10, 7), 6, 2, 29 },
                    { 30, new DateOnly(2025, 10, 6), 1, 2, 30 },
                    { 31, new DateOnly(2025, 10, 5), 3, 2, 31 },
                    { 32, new DateOnly(2025, 10, 4), 9, 3, 32 },
                    { 33, new DateOnly(2025, 10, 3), 6, 3, 33 },
                    { 34, new DateOnly(2025, 10, 2), 3, 1, 34 },
                    { 35, new DateOnly(2025, 10, 1), 6, 2, 35 },
                    { 36, new DateOnly(2025, 9, 30), 4, 2, 36 },
                    { 37, new DateOnly(2025, 9, 29), 7, 2, 37 },
                    { 38, new DateOnly(2025, 9, 28), 10, 1, 38 },
                    { 39, new DateOnly(2025, 9, 27), 4, 2, 39 },
                    { 40, new DateOnly(2025, 9, 26), 7, 1, 40 },
                    { 41, new DateOnly(2025, 9, 25), 8, 2, 41 },
                    { 42, new DateOnly(2025, 9, 24), 6, 1, 42 },
                    { 43, new DateOnly(2025, 9, 23), 2, 1, 43 },
                    { 44, new DateOnly(2025, 9, 22), 1, 3, 44 },
                    { 45, new DateOnly(2025, 9, 21), 4, 2, 45 },
                    { 46, new DateOnly(2025, 9, 20), 10, 2, 46 },
                    { 47, new DateOnly(2025, 9, 19), 4, 1, 47 },
                    { 48, new DateOnly(2025, 9, 18), 3, 3, 48 },
                    { 49, new DateOnly(2025, 9, 17), 8, 1, 49 },
                    { 50, new DateOnly(2025, 9, 16), 1, 1, 50 },
                    { 51, new DateOnly(2025, 9, 15), 4, 3, 51 },
                    { 52, new DateOnly(2025, 9, 14), 1, 1, 52 },
                    { 53, new DateOnly(2025, 9, 13), 3, 2, 53 },
                    { 54, new DateOnly(2025, 9, 12), 9, 2, 54 },
                    { 55, new DateOnly(2025, 9, 11), 7, 2, 55 },
                    { 56, new DateOnly(2025, 9, 10), 1, 3, 56 },
                    { 57, new DateOnly(2025, 9, 9), 1, 3, 57 },
                    { 58, new DateOnly(2025, 9, 8), 5, 1, 58 },
                    { 59, new DateOnly(2025, 9, 7), 1, 2, 59 },
                    { 60, new DateOnly(2025, 9, 6), 2, 3, 60 },
                    { 61, new DateOnly(2025, 9, 5), 6, 1, 61 },
                    { 62, new DateOnly(2025, 9, 4), 3, 1, 62 },
                    { 63, new DateOnly(2025, 9, 3), 10, 1, 63 },
                    { 64, new DateOnly(2025, 9, 2), 2, 3, 64 },
                    { 65, new DateOnly(2025, 9, 1), 1, 1, 65 },
                    { 66, new DateOnly(2025, 8, 31), 3, 3, 66 },
                    { 67, new DateOnly(2025, 8, 30), 9, 3, 67 },
                    { 68, new DateOnly(2025, 8, 29), 8, 3, 68 },
                    { 69, new DateOnly(2025, 8, 28), 2, 3, 69 },
                    { 70, new DateOnly(2025, 8, 27), 6, 3, 70 },
                    { 71, new DateOnly(2025, 8, 26), 1, 1, 71 },
                    { 72, new DateOnly(2025, 8, 25), 7, 2, 72 },
                    { 73, new DateOnly(2025, 8, 24), 10, 3, 73 },
                    { 74, new DateOnly(2025, 8, 23), 4, 1, 74 },
                    { 75, new DateOnly(2025, 8, 22), 9, 2, 75 },
                    { 76, new DateOnly(2025, 8, 21), 2, 1, 76 },
                    { 77, new DateOnly(2025, 8, 20), 5, 1, 77 },
                    { 78, new DateOnly(2025, 8, 19), 4, 1, 78 },
                    { 79, new DateOnly(2025, 8, 18), 6, 3, 79 },
                    { 80, new DateOnly(2025, 8, 17), 7, 1, 80 },
                    { 81, new DateOnly(2025, 8, 16), 9, 1, 81 },
                    { 82, new DateOnly(2025, 8, 15), 9, 2, 82 },
                    { 83, new DateOnly(2025, 8, 14), 6, 2, 83 },
                    { 84, new DateOnly(2025, 8, 13), 10, 1, 84 },
                    { 85, new DateOnly(2025, 8, 12), 9, 3, 85 },
                    { 86, new DateOnly(2025, 8, 11), 7, 2, 86 },
                    { 87, new DateOnly(2025, 8, 10), 3, 1, 87 },
                    { 88, new DateOnly(2025, 8, 9), 5, 1, 88 },
                    { 89, new DateOnly(2025, 8, 8), 7, 3, 89 },
                    { 90, new DateOnly(2025, 8, 7), 10, 1, 90 },
                    { 91, new DateOnly(2025, 8, 6), 3, 3, 91 },
                    { 92, new DateOnly(2025, 8, 5), 4, 3, 92 },
                    { 93, new DateOnly(2025, 8, 4), 9, 3, 93 },
                    { 94, new DateOnly(2025, 8, 3), 3, 2, 94 },
                    { 95, new DateOnly(2025, 8, 2), 3, 1, 95 },
                    { 96, new DateOnly(2025, 8, 1), 8, 1, 96 },
                    { 97, new DateOnly(2025, 7, 31), 4, 2, 97 },
                    { 98, new DateOnly(2025, 7, 30), 6, 1, 98 },
                    { 99, new DateOnly(2025, 7, 29), 7, 2, 99 },
                    { 100, new DateOnly(2025, 7, 28), 5, 2, 100 }
                });

            migrationBuilder.InsertData(
                table: "AppreciationAndGrades",
                columns: new[] { "ID", "AppreciationID", "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[,]
                {
                    { 6, 6, null, 100m, 98m },
                    { 7, 7, null, 84m, 75m },
                    { 8, 8, null, 90m, 85m },
                    { 9, 9, null, 95m, 90m },
                    { 10, 10, null, 79m, 70m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_GradesTypeID",
                table: "AppreciationAndGrades",
                column: "GradesTypeID");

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
                name: "IX_TeacherAttendance_TeacherID",
                table: "TeacherAttendance",
                column: "TeacherID");

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradesTypeID",
                table: "AppreciationAndGrades",
                column: "GradesTypeID",
                principalTable: "GradesType",
                principalColumn: "ID");
        }
    }
}
