using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeacherTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Courses",
                table: "Teacher");

            migrationBuilder.DropColumn(
                name: "Idnumber",
                table: "Teacher");

            migrationBuilder.DropColumn(
                name: "IsAdministrator",
                table: "Teacher");

            migrationBuilder.DropColumn(
                name: "IsMojaz",
                table: "Teacher");

            migrationBuilder.DropColumn(
                name: "MaritalStatus",
                table: "Teacher");

            migrationBuilder.RenameColumn(
                name: "IsIjazah",
                table: "Employee",
                newName: "IsMojaz");

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 4,
                column: "TeacherID",
                value: 4);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 5,
                column: "TeacherID",
                value: 5);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 6,
                column: "TeacherID",
                value: 6);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 7,
                column: "TeacherID",
                value: 7);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 8,
                column: "TeacherID",
                value: 8);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 9,
                column: "TeacherID",
                value: 9);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 10,
                column: "TeacherID",
                value: 10);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsMojaz",
                table: "Employee",
                newName: "IsIjazah");

            migrationBuilder.AddColumn<string>(
                name: "Courses",
                table: "Teacher",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Idnumber",
                table: "Teacher",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsAdministrator",
                table: "Teacher",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMojaz",
                table: "Teacher",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MaritalStatus",
                table: "Teacher",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 4,
                column: "TeacherID",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 5,
                column: "TeacherID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 6,
                column: "TeacherID",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 7,
                column: "TeacherID",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 8,
                column: "TeacherID",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 9,
                column: "TeacherID",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 10,
                column: "TeacherID",
                value: 3);
        }
    }
}
