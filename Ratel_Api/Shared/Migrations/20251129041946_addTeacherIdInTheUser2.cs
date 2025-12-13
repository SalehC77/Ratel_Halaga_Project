using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addTeacherIdInTheUser2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "7bc2acc5-efc5-4565-a55e-96ee120a9e68", "AQAAAAIAAYagAAAAEERfUzyrtD316uwK/+y+JIJPURYedy2EqMS0la2UMhG7PoA+nDa7655H80/lhVaFhQ==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "TeacherId" },
                values: new object[] { "bc47ca73-df5e-4dff-b8ef-4067a685d5be", "AQAAAAIAAYagAAAAEGnkm6ClgAaqSFXLjDjUTvAcwBMr6IM+5kMExN5YJJ6bD8aDksznRO9TrqtM2kVmdw==", 1 });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 655, DateTimeKind.Local).AddTicks(6405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5621));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5631));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5639));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5694));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5700));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5706));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5742));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5765));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5776));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5779));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5786));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5789));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5839));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5845));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5854));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5857));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5860));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5865));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5899));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5902));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5911));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5936));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5939));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5942));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5976));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5979));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5982));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5985));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(5997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6008));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6011));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6029));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6032));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6050));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6056));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6058));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6091));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6094));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6097));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6100));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6103));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6106));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6109));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6132));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 28, 20, 19, 43, 713, DateTimeKind.Local).AddTicks(6138));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "TeacherId" },
                values: new object[] { "8a9ba505-ac10-4680-b345-44663f24da7f", "AQAAAAIAAYagAAAAEJT0ZgUg1YGJEUTN6jzSs5MDv+Uk8N+I233dMi9S1MfAGIy3f0S9QPqWrP4ALc6N+w==", null });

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
    }
}
