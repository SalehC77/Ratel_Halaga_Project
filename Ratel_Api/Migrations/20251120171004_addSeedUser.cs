using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addSeedUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyMemorizationMistake_DailyMemorizations_DailyMemorizationId",
                table: "DailyMemorizationMistake");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyMemorizationMistake_MistakeType_MistakeTypeId",
                table: "DailyMemorizationMistake");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DailyMemorizationMistake",
                table: "DailyMemorizationMistake");

            migrationBuilder.RenameTable(
                name: "DailyMemorizationMistake",
                newName: "DailyMemorizationMistakes");

            migrationBuilder.RenameIndex(
                name: "IX_DailyMemorizationMistake_MistakeTypeId",
                table: "DailyMemorizationMistakes",
                newName: "IX_DailyMemorizationMistakes_MistakeTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_DailyMemorizationMistake_DailyMemorizationId",
                table: "DailyMemorizationMistakes",
                newName: "IX_DailyMemorizationMistakes_DailyMemorizationId");

            migrationBuilder.AlterColumn<decimal>(
                name: "ExamDegree",
                table: "Exam",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DailyMemorizationMistakes",
                table: "DailyMemorizationMistakes",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "32234219-2fd4-46a5-bf7c-e0a65c446f3f", "AQAAAAIAAYagAAAAEGYTt4R1ur0ArayXJ5O62S/0vv9kreamV/TtlPruzQFvKQnH1Z154zRZstufgOKJzQ==" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmationCode", "EmailConfirmationCodeExpiresAt", "EmailConfirmed", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PersonId", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TeacherId", "TwoFactorEnabled", "UserName" },
                values: new object[] { 2, 0, "9ba8957e-34a3-407c-a205-34fb9e4020df", "user@example.com", null, null, true, false, false, null, "USER1@EXAMPLE.COM", "USER1", "AQAAAAIAAYagAAAAEAn+d19kuexXXCj/p6edUSFw26Go9uQizx04F+VTnnlpkXbwrYuuoLDAua99WWg6Uw==", 11, null, false, "SECURITY_STAMP_USER1", null, false, "user" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7860));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7866));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7912));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7954));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7957));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7960));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7969));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7972));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7978));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7981));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(7984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8004));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8013));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8016));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8022));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8031));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8054));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8058));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8066));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8069));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8076));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8092));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8095));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8098));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8100));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8103));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8123));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8126));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8132));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8141));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8171));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8177));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8183));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8186));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8189));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8191));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8209));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8212));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8218));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8254));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8260));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8263));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8269));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8278));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8280));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8304));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8313));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8319));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8326));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8332));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8335));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8338));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8341));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 9, 10, 1, 625, DateTimeKind.Local).AddTicks(8350));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 2, 2 });

            migrationBuilder.AddForeignKey(
                name: "FK_DailyMemorizationMistakes_DailyMemorizations_DailyMemorizationId",
                table: "DailyMemorizationMistakes",
                column: "DailyMemorizationId",
                principalTable: "DailyMemorizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyMemorizationMistakes_MistakeType_MistakeTypeId",
                table: "DailyMemorizationMistakes",
                column: "MistakeTypeId",
                principalTable: "MistakeType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DailyMemorizationMistakes_DailyMemorizations_DailyMemorizationId",
                table: "DailyMemorizationMistakes");

            migrationBuilder.DropForeignKey(
                name: "FK_DailyMemorizationMistakes_MistakeType_MistakeTypeId",
                table: "DailyMemorizationMistakes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DailyMemorizationMistakes",
                table: "DailyMemorizationMistakes");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.RenameTable(
                name: "DailyMemorizationMistakes",
                newName: "DailyMemorizationMistake");

            migrationBuilder.RenameIndex(
                name: "IX_DailyMemorizationMistakes_MistakeTypeId",
                table: "DailyMemorizationMistake",
                newName: "IX_DailyMemorizationMistake_MistakeTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_DailyMemorizationMistakes_DailyMemorizationId",
                table: "DailyMemorizationMistake",
                newName: "IX_DailyMemorizationMistake_DailyMemorizationId");

            migrationBuilder.AlterColumn<int>(
                name: "ExamDegree",
                table: "Exam",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DailyMemorizationMistake",
                table: "DailyMemorizationMistake",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "690e7031-5682-4fd1-8122-c4d73263e630", "AQAAAAIAAYagAAAAELb3Mc7IiY7biJ+dcRPy/e/NBTMiUTHZq6EBx72Q7RTBhiHb1Bq7BJnyoF57kxqvIw==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4748));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4754));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4757));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4760));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4763));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4772));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4803));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4808));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4812));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4816));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4822));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4828));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4831));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4835));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4893));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4906));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4909));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4912));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4915));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4924));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4946));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4949));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4952));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4960));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4969));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4972));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(4984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5008));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5012));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5018));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5021));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5024));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5027));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5037));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5058));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5072));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5081));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5084));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5090));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5094));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5118));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5121));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5133));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5136));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5142));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5145));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5156));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5167));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5173));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5175));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5178));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5181));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5184));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5198));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 20, 4, 59, 41, 771, DateTimeKind.Local).AddTicks(5201));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.AddForeignKey(
                name: "FK_DailyMemorizationMistake_DailyMemorizations_DailyMemorizationId",
                table: "DailyMemorizationMistake",
                column: "DailyMemorizationId",
                principalTable: "DailyMemorizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DailyMemorizationMistake_MistakeType_MistakeTypeId",
                table: "DailyMemorizationMistake",
                column: "MistakeTypeId",
                principalTable: "MistakeType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
