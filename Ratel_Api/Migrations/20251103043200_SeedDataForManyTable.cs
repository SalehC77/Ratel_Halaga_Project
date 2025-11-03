using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataForManyTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_Appreciations_AppreciationID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appreciations",
                table: "Appreciations");

            migrationBuilder.RenameTable(
                name: "Appreciations",
                newName: "Appreciation");

            migrationBuilder.AlterColumn<decimal>(
                name: "Degree",
                table: "MistakeType",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "TypeName",
                table: "GradesType",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Degree",
                table: "ExamType",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<string>(
                name: "AppreciationName",
                table: "Appreciation",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appreciation",
                table: "Appreciation",
                column: "ID");

            migrationBuilder.InsertData(
                table: "Appreciation",
                columns: new[] { "ID", "AppreciationName" },
                values: new object[,]
                {
                    { 1, "جهد ممتاز" },
                    { 2, "تقدم كبير" },
                    { 3, "عمل جيد" },
                    { 4, "أداء متوسط" },
                    { 5, "يحتاج إلى تحسين" },
                    { 6, "إنجاز متميز" },
                    { 7, "تحسن مستمر" },
                    { 8, "مجتهد" },
                    { 9, "انضباط رائع" },
                    { 10, "سلوك إيجابي" }
                });

            migrationBuilder.InsertData(
                table: "ExamType",
                columns: new[] { "Id", "Degree", "Name" },
                values: new object[,]
                {
                    { 1, 50m, "اختبار منتصف الفصل" },
                    { 2, 100m, "الاختبار النهائي" },
                    { 3, 10m, "اختبار أسبوعي" },
                    { 4, 25m, "اختبار شهري" },
                    { 5, 40m, "اختبار ربع سنوي" },
                    { 6, 15m, "اختبار شفهي" },
                    { 7, 20m, "اختبار عملي" },
                    { 8, 30m, "اختبار مراجعة" },
                    { 9, 5m, "اختبار مفاجئ" },
                    { 10, 50m, "اختبار تعويضي" }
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

            migrationBuilder.InsertData(
                table: "MistakeType",
                columns: new[] { "Id", "Degree", "Name" },
                values: new object[,]
                {
                    { 1, 1.0m, "خطأ في النطق" },
                    { 2, 2.0m, "كلمة ناقصة" },
                    { 3, 1.5m, "كلمة زائدة" },
                    { 4, 3.0m, "تجاوز آية" },
                    { 5, 1.0m, "خطأ في أحكام التجويد" },
                    { 6, 2.5m, "نقص في الحفظ" },
                    { 7, 1.5m, "ضعف في الاسترجاع" },
                    { 8, 2.0m, "خطأ في المعنى" },
                    { 9, 0.5m, "بطء في التلاوة" },
                    { 10, 1.0m, "قلة التركيز" }
                });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(586));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(617));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(631));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(637));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(644));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(652));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(667));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(687));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(690));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(694));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(700));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(706));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(735));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(738));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(741));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(744));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(747));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(753));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(756));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(762));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(765));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(803));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(808));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(814));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(831));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(837));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(849));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(856));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(859));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(862));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(886));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(889));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(892));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(923));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(943));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(956));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(959));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(974));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1004));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1014));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1024));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1050));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1056));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1063));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1076));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1079));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1082));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1101));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1104));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1111));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1121));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1131));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1137));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1140));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1167));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1173));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1176));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1199));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1202));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1228));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1231));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1234));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1240));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1254));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1258));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1281));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1284));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1293));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1296));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1299));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1303));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1333));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1345));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1348));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1351));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1355));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1358));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1361));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1378));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1381));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1384));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1390));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1396));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1399));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1402));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1425));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1428));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1431));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1437));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1449));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1456));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1459));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1478));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1481));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1484));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1490));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1537));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1540));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1543));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1546));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1549));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1576));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1579));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1582));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1605));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1608));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1631));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1635));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1638));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1644));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1647));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1654));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1657));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1685));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1689));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1700));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1706));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1721));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1747));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1753));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1756));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1762));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1765));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1771));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1777));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1803));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1809));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1814));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1820));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1828));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1845));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1854));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1857));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1866));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1873));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1876));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1892));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1896));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1899));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1902));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1911));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1923));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1944));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1956));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1959));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1962));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1965));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1974));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1981));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(1984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2004));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2013));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2016));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2022));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2031));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2048));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2054));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2063));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2066));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2069));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2072));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2099));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2105));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2111));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2114));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2123));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2126));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2156));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2167));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2197));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2200));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2203));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2209));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2212));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2218));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2221));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2230));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2255));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2258));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2262));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2265));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2268));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2274));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2277));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2280));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2303));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2318));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2350));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2353));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2356));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2365));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2368));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2373));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2396));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2399));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2402));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2411));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2414));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2417));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2426));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2449));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2461));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2465));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2468));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2474));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2480));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2508));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2517));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2520));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2523));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2526));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2543));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2546));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2585));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2591));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2617));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2620));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2632));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2635));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2638));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2658));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2661));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2664));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2667));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2676));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2689));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2695));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2721));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2724));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2742));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2776));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2801));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2818));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2824));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2841));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2866));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2873));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2879));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2894));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2913));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 31, 57, 836, DateTimeKind.Local).AddTicks(2931));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                column: "Status",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                column: "RecordedBy",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                column: "RecordedBy",
                value: 10);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                column: "RecordedBy",
                value: 10);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                column: "RecordedBy",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                column: "RecordedBy",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                column: "RecordedBy",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                column: "RecordedBy",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                column: "RecordedBy",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                column: "RecordedBy",
                value: 10);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                column: "RecordedBy",
                value: 8);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                column: "RecordedBy",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                column: "RecordedBy",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                column: "Status",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                column: "RecordedBy",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                column: "Status",
                value: 3);

            migrationBuilder.InsertData(
                table: "AppreciationAndGrades",
                columns: new[] { "ID", "AppreciationID", "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[,]
                {
                    { 1, 1, 1, 100, 95 },
                    { 2, 2, 2, 94, 90 },
                    { 3, 3, 3, 89, 80 },
                    { 4, 4, 4, 79, 70 },
                    { 5, 5, 5, 69, 60 },
                    { 6, 6, 7, 100, 98 },
                    { 7, 7, 8, 84, 75 },
                    { 8, 8, 3, 90, 85 },
                    { 9, 9, 2, 95, 90 },
                    { 10, 10, 4, 79, 70 }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_Appreciation_AppreciationID",
                table: "AppreciationAndGrades",
                column: "AppreciationID",
                principalTable: "Appreciation",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID",
                principalTable: "GradesType",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_Appreciation_AppreciationID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appreciation",
                table: "Appreciation");

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 5);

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
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ExamType",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MistakeType",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Appreciation",
                keyColumn: "ID",
                keyValue: 5);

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

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "GradesType",
                keyColumn: "ID",
                keyValue: 8);

            migrationBuilder.RenameTable(
                name: "Appreciation",
                newName: "Appreciations");

            migrationBuilder.AlterColumn<decimal>(
                name: "Degree",
                table: "MistakeType",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<string>(
                name: "TypeName",
                table: "GradesType",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<decimal>(
                name: "Degree",
                table: "ExamType",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AlterColumn<string>(
                name: "AppreciationName",
                table: "Appreciations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appreciations",
                table: "Appreciations",
                column: "ID");

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3122));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3149));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3179));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3207));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3212));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3217));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3319));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3334));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3349));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3395));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3409));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3414));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3419));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3525));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3573));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3608));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3642));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3757));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3787));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3793));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3860));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3875));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4003));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4024));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4037));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4044));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4143));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4179));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4220));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4225));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4292));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4326));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4369));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4379));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4398));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4403));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4415));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4447));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4453));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4560));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4570));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4580));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4585));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4640));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4693));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4755));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4784));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4789));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4799));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4841));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4864));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4874));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4911));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4926));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4943));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4996));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5023));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5033));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5048));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5106));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5149));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5234));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5239));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5281));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5286));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5291));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5311));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5352));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5357));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5367));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5419));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5438));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5443));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5453));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5468));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5516));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5526));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5535));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5540));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5618));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5633));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5646));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5674));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5693));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5725));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5758));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5763));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5858));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5890));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5973));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5978));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5993));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6045));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6050));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6055));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6065));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6113));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6125));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6140));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6145));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6155));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6196));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6201));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6228));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6233));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6239));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6253));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6288));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6317));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6426));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6498));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6503));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6508));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6522));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6576));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6632));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6677));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6708));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6713));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6731));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6790));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6805));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6824));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6839));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6867));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6872));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6896));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6936));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6941));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6986));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7068));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7082));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7092));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7097));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7112));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7156));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7166));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7185));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7262));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7327));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                column: "RecordedBy",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                column: "RecordedBy",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                column: "RecordedBy",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                column: "RecordedBy",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                column: "RecordedBy",
                value: 4);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                column: "RecordedBy",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                column: "RecordedBy",
                value: 5);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                column: "RecordedBy",
                value: 8);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                column: "Status",
                value: 3);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                column: "RecordedBy",
                value: 7);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                column: "RecordedBy",
                value: 9);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                column: "RecordedBy",
                value: 6);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99,
                columns: new[] { "RecordedBy", "Status" },
                values: new object[] { 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                column: "Status",
                value: 1);

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_Appreciations_AppreciationID",
                table: "AppreciationAndGrades",
                column: "AppreciationID",
                principalTable: "Appreciations",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID",
                principalTable: "GradesType",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
