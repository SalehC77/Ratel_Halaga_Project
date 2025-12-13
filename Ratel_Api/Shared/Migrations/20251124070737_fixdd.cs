using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class fixdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "cdd582d4-3273-4e95-9e40-b01f4a03639e", "AQAAAAIAAYagAAAAENPBYjlIiHT6Sfv2dfvgrWLgqjVFZ6M4vzAWZbEdCUPHsqOEqnyYQdIc3Ye/iCLU5w==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "Email", "PasswordHash" },
                values: new object[] { "8a9ba505-ac10-4680-b345-44663f24da7f", "user@gmail.com", "AQAAAAIAAYagAAAAEJT0ZgUg1YGJEUTN6jzSs5MDv+Uk8N+I233dMi9S1MfAGIy3f0S9QPqWrP4ALc6N+w==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 459, DateTimeKind.Local).AddTicks(1012));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4245));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4325));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4333));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4341));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4348));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4356));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4363));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4370));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4441));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4449));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4456));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4464));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4478));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4508));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4574));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4589));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4644));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4658));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4731));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4738));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4752));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4760));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4767));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4814));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4828));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4837));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4892));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4922));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4959));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4972));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4979));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(4994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5003));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5011));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5018));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5032));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5090));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5098));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5105));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5112));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5119));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5133));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5140));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5155));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5199));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5221));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5238));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5269));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5278));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5292));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5307));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5328));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5343));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5366));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5399));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5407));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 7, 33, 470, DateTimeKind.Local).AddTicks(5415));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "f7a6d093-0dfe-429e-8d16-c73174d8ad9e", "AQAAAAIAAYagAAAAEHomiUuDPOksK08j20KL6+9uKhtO4XjJ9En/1hxs2YJvXpBiqFXIXzN/Wjn2jw2Z1w==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "Email", "PasswordHash" },
                values: new object[] { "d2770bc1-9c95-4084-8cc6-5e9f441d72eb", "user@GMAIL.com", "AQAAAAIAAYagAAAAEFgO7jWDlFS4EvKuMsbniYTo1RjTrnWsp135VPnEvl5kViZqkFaojc3rXDWbS7bKAw==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 322, DateTimeKind.Local).AddTicks(6653));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(976));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1021));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1027));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1031));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1114));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1118));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1122));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1126));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1142));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1194));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1198));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1202));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1231));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1235));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1256));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1289));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1293));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1313));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1326));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1358));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1366));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1390));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1394));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1398));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1412));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1416));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1420));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1428));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1432));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1436));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1440));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1465));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1483));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1491));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1503));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1506));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1518));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1542));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1546));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1561));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1569));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1576));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1580));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1586));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1603));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1610));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1618));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1649));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1653));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1657));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 23, 23, 0, 26, 329, DateTimeKind.Local).AddTicks(1661));
        }
    }
}
