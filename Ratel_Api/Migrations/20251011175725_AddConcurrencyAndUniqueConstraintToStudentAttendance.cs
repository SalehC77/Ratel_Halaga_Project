using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class AddConcurrencyAndUniqueConstraintToStudentAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TeacherAttendance_RecordedByNavigationId",
                table: "TeacherAttendance");

            migrationBuilder.DropIndex(
                name: "IX_StudentAttendance_HalaqaId",
                table: "StudentAttendance");

            migrationBuilder.DropColumn(
                name: "RecordedByNavigationId",
                table: "TeacherAttendance");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "StudentAttendance",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "UQ_StudentAttendance_Composite",
                table: "StudentAttendance",
                columns: new[] { "HalaqaId", "StudentId", "date" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UQ_StudentAttendance_Composite",
                table: "StudentAttendance");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "StudentAttendance");

            migrationBuilder.AddColumn<string>(
                name: "RecordedByNavigationId",
                table: "TeacherAttendance",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAttendance_RecordedByNavigationId",
                table: "TeacherAttendance",
                column: "RecordedByNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAttendance_HalaqaId",
                table: "StudentAttendance",
                column: "HalaqaId");
        }
    }
}
