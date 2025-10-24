using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class cahngeColumnTypeFromNvarcharToingtertoincraeseeperformance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAttendance_Teacher_TeacherID",
                table: "TeacherAttendance");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherID",
                table: "TeacherAttendance",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "TeacherAttendance",
                type: "int",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAttendance_Teacher_TeacherID",
                table: "TeacherAttendance",
                column: "TeacherID",
                principalTable: "Teacher",
                principalColumn: "TeacherID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAttendance_Teacher_TeacherID",
                table: "TeacherAttendance");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherID",
                table: "TeacherAttendance",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "TeacherAttendance",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 20);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAttendance_Teacher_TeacherID",
                table: "TeacherAttendance",
                column: "TeacherID",
                principalTable: "Teacher",
                principalColumn: "TeacherID");
        }
    }
}
