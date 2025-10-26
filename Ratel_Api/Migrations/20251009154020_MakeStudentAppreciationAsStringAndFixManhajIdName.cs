using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class MakeStudentAppreciationAsStringAndFixManhajIdName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exam_Manhaj_ManahjID",
                table: "Exam");

            migrationBuilder.RenameColumn(
                name: "ManahjID",
                table: "Exam",
                newName: "ManhajID");

            migrationBuilder.RenameIndex(
                name: "IX_Exam_ManahjID",
                table: "Exam",
                newName: "IX_Exam_ManhajID");

            migrationBuilder.AlterColumn<string>(
                name: "StudentAppreciation",
                table: "Exam",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_Manhaj_ManhajID",
                table: "Exam",
                column: "ManhajID",
                principalTable: "Manhaj",
                principalColumn: "ManhajID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Exam_Manhaj_ManhajID",
                table: "Exam");

            migrationBuilder.RenameColumn(
                name: "ManhajID",
                table: "Exam",
                newName: "ManahjID");

            migrationBuilder.RenameIndex(
                name: "IX_Exam_ManhajID",
                table: "Exam",
                newName: "IX_Exam_ManahjID");

            migrationBuilder.AlterColumn<int>(
                name: "StudentAppreciation",
                table: "Exam",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Exam_Manhaj_ManahjID",
                table: "Exam",
                column: "ManahjID",
                principalTable: "Manhaj",
                principalColumn: "ManhajID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
