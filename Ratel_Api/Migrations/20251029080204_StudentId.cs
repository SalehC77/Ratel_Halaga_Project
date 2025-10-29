using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class StudentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudentID",
                table: "Manhaj",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Manhaj",
                keyColumn: "ManhajID",
                keyValue: 1,
                column: "StudentID",
                value: null);

            migrationBuilder.UpdateData(
                table: "Manhaj",
                keyColumn: "ManhajID",
                keyValue: 2,
                column: "StudentID",
                value: null);

            migrationBuilder.UpdateData(
                table: "Manhaj",
                keyColumn: "ManhajID",
                keyValue: 3,
                column: "StudentID",
                value: null);

            migrationBuilder.UpdateData(
                table: "Manhaj",
                keyColumn: "ManhajID",
                keyValue: 4,
                column: "StudentID",
                value: null);

            migrationBuilder.UpdateData(
                table: "Manhaj",
                keyColumn: "ManhajID",
                keyValue: 5,
                column: "StudentID",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Manhaj_StudentID",
                table: "Manhaj",
                column: "StudentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Manhaj_Student_StudentID",
                table: "Manhaj",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "StudentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Manhaj_Student_StudentID",
                table: "Manhaj");

            migrationBuilder.DropIndex(
                name: "IX_Manhaj_StudentID",
                table: "Manhaj");

            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "Manhaj");
        }
    }
}
