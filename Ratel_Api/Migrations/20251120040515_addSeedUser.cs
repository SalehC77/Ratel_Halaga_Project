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


            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: "1");

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: "2");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmationCode", "EmailConfirmationCodeExpiresAt", "EmailConfirmed", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PersonId", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TeacherId", "TwoFactorEnabled", "UserName" },
                values: new object[] { 1, 0, "3a37be09-b69a-439a-ad07-1dd52ddb5be3", "admin.com", null, null, true, false, false, null, "ADMIN.COM", "ADMIN", "AQAAAAIAAYagAAAAEGkYzsNaqhMsT0G6R1oCQmX6s/ueBrASANELG4bTX/S+9h80Ob6StGOv5Th3kZuqsA==", 10, null, false, "SECURITY_STAMP_ADMIN", null, false, "admin" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(4871));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5367));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5381));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5385));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5432));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5437));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5441));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5451));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5460));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5465));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5481));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5512));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5516));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5525));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5530));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5543));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5549));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5554));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5558));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5563));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5593));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5616));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5620));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5624));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5633));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5638));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5664));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5687));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5696));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5701));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5716));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5725));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5729));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5734));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5760));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5787));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5796));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5805));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5809));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5835));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5857));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5865));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5873));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5878));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5887));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5913));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5922));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5926));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5944));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5952));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5957));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5961));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5965));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5970));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5979));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5992));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(5997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 20, 5, 13, 442, DateTimeKind.Local).AddTicks(6001));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 11, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 11, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 11, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 11, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 11, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 11, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 11, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 11, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 11, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 11, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 11, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 11, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "date",
                value: new DateOnly(2025, 10, 19));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                column: "date",
                value: new DateOnly(2025, 10, 3));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "date",
                value: new DateOnly(2025, 9, 19));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                column: "date",
                value: new DateOnly(2025, 9, 5));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                column: "date",
                value: new DateOnly(2025, 9, 4));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 11) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1, 1 });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6378));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6845));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6849));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6909));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6913));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6925));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6930));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6934));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6938));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6942));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6992));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(6997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7009));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7013));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7041));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7045));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7049));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7062));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7066));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7084));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7092));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7118));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7122));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7126));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7143));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7166));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7197));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7201));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7226));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7230));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7241));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7259));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7263));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7320));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7328));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7332));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7341));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7368));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7384));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7396));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7400));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7404));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7431));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7443));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7447));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7451));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7459));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 18, 21, 39, 27, 258, DateTimeKind.Local).AddTicks(7476));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 11, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 11, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 11, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 11, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 11, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 11, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 11, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 11, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 11, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 11, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 11, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 11, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "date",
                value: new DateOnly(2025, 10, 18));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                column: "date",
                value: new DateOnly(2025, 10, 2));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "date",
                value: new DateOnly(2025, 9, 18));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                column: "date",
                value: new DateOnly(2025, 9, 4));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                column: "date",
                value: new DateOnly(2025, 9, 3));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 10) });

            migrationBuilder.AddForeignKey(
                name: "FK__Student__ParentI__74AE54BC",
                table: "Student",
                column: "ParentID",
                principalTable: "Parents",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
