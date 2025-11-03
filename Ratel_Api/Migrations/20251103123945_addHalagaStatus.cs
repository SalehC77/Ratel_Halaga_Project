using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addHalagaStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Halaqa",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 1,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 2,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 3,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 4,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 5,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 6,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 7,
                column: "Status",
                value: 2);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 8,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 9,
                column: "Status",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 10,
                column: "Status",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7541));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7544));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7557));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7560));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7563));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7569));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7591));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7613));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7616));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7631));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7637));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7654));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7657));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7666));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7669));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7675));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7685));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7708));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7714));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7726));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7729));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7748));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7767));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7777));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7786));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7789));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7826));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7832));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7835));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7841));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7892));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7913));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7930));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7933));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7936));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7939));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7942));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7954));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7961));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7986));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7989));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7992));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(7998));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8008));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8011));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8014));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8041));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8044));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8058));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8076));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8093));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8099));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8105));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8111));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8114));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8136));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8149));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8168));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8171));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8177));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8183));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8193));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8196));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8216));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8226));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8235));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8238));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8241));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8264));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8267));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8270));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8273));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8279));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8291));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8304));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8334));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8337));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8343));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8346));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8349));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8352));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8373));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8379));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8385));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8391));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8394));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8397));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8411));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8414));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8432));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8451));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8454));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8457));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8460));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8466));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8489));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8498));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8504));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8513));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8568));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8608));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8617));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8620));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8632));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8639));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8656));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8662));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8665));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8668));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8671));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8700));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8706));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8743));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8746));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8761));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8767));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8803));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8809));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8812));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8815));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8839));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8845));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8849));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8852));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8855));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8858));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8864));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8867));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8887));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8890));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8893));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8918));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8924));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8954));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8957));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8974));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(8998));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9018));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9022));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9031));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9037));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9046));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9049));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9081));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9084));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9090));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9093));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9099));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9105));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9111));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9132));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9156));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9168));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9172));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9189));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9193));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9196));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9199));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9202));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9208));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9211));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9217));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9220));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9240));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9246));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9264));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9267));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9270));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9273));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9279));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9318));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9333));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9365));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9368));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9371));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9380));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9385));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9391));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9411));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9414));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9417));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9420));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9426));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9430));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9433));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9436));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9464));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9470));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9476));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9479));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9486));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9489));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9512));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9516));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9537));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9568));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9585));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9591));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9597));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9600));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9621));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9624));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9648));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9654));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9657));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9664));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9667));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9676));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9701));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9708));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9714));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9726));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9729));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9732));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9752));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9755));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9758));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9761));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9767));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9777));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9786));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9804));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9820));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9826));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9855));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9858));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9864));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9894));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9911));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9938));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9941));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9944));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9956));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9959));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9962));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9982));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9985));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9992));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 103, DateTimeKind.Local).AddTicks(9998));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(1));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(4));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(7));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(12));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(15));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(18));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(21));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(24));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(27));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(33));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 4, 39, 40, 104, DateTimeKind.Local).AddTicks(36));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                column: "date",
                value: new DateOnly(2025, 11, 1));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                column: "date",
                value: new DateOnly(2025, 10, 5));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                column: "date",
                value: new DateOnly(2025, 10, 4));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                column: "date",
                value: new DateOnly(2025, 9, 19));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 7, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 7, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 7, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 7, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 7, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 7, 26) });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 2), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 1), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 10, 31), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 30), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 29), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 28), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 27), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                column: "Date",
                value: new DateOnly(2025, 10, 26));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 25), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 24), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 23), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 22), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 21), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 20), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 19), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 18), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 17), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 16), 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 15), 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 14), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 13), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 12), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 11), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 10), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 9), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 8), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 7), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 6), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 5), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 4), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 3), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 2), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 1), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 30), 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 29), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 28), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 27), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 26), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 25), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 24), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 41,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 23), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 22), 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 21), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 44,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 20), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                column: "Date",
                value: new DateOnly(2025, 9, 19));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 18), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 17), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 16), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 15), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 14), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 13), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 12), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                column: "Date",
                value: new DateOnly(2025, 9, 11));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 10), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 9), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 8), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 7), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 6), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 5), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 4), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 3), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 2), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 1), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 31), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 30), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 29), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 28), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 27), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 26), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 25), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 24), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 72,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 23), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 22), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 21), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 20), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 19), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 18), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 17), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 79,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 16), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 15), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 14), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 13), 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 12), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 11), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 10), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 9), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 8), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 7), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 6), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 5), 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 4), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 92,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 3), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 2), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 1), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 31), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 30), 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 29), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 28), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 27), 7, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 26), 3, 2 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Halaqa");

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4868));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4886));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4892));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4960));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4966));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4982));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(4995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5001));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5011));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5042));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5058));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5074));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5080));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5145));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5155));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5166));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5172));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5179));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5184));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5191));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5197));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5235));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5246));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5256));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5261));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5267));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5277));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5288));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5323));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5328));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5334));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5363));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5369));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5397));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5447));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5478));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5484));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5489));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5494));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5540));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5551));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5561));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5567));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5577));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5583));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5618));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5639));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5644));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5649));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5665));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5671));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5702));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5729));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5734));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5756));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5789));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5839));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5857));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5887));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5893));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5925));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5938));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5943));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5978));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5989));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(5999));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6012));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6022));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6033));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6063));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6068));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6079));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6084));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6089));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6097));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6112));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6118));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6148));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6163));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6175));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6186));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6191));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6196));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6201));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6233));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6249));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6254));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6260));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6288));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6293));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6299));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6334));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6340));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6345));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6356));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6361));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6366));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6371));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6412));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6417));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6428));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6444));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6466));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6504));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6515));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6525));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6536));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6541));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6552));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6582));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6593));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6605));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6610));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6621));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6631));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6642));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6687));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6693));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6716));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6721));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6732));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6737));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6742));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6786));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6797));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6808));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6813));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6824));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6835));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6866));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6872));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6887));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6893));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6919));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6965));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6976));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6981));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6986));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6992));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(6997));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7049));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7054));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7059));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7065));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7076));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7081));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7143));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7148));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7192));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7233));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7238));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7249));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7254));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7277));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7284));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7320));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7325));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7346));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7352));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7358));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7369));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7375));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7404));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7410));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7418));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7442));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7447));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7516));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7527));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7532));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7537));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7551));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7557));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7620));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7646));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7677));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7694));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7725));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7731));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7771));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7777));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7787));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7793));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7798));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7803));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7808));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7815));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7820));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7855));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7866));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7871));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7876));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7889));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7951));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7956));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7961));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7986));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(7996));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8027));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8033));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8045));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8056));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8072));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8077));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8082));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8113));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8119));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8140));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8157));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8167));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8202));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8208));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8213));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8218));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8235));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8240));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8245));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8256));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8293));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8303));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8319));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8335));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8345));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8381));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8397));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8413));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8418));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8428));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8475));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8480));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8491));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8512));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8518));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8524));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8553));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8560));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8576));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8587));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8597));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8608));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8650));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8656));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8661));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8689));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8694));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8734));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8755));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8760));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8771));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8776));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8818));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8859));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8864));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8875));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8880));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8886));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8902));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8913));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 20, 58, 50, 316, DateTimeKind.Local).AddTicks(8918));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                column: "date",
                value: new DateOnly(2025, 10, 31));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                column: "date",
                value: new DateOnly(2025, 10, 4));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                column: "date",
                value: new DateOnly(2025, 10, 3));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                column: "date",
                value: new DateOnly(2025, 9, 18));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 7, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 7, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 7, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 7, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 7, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 7, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 7, 25) });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 1), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 31), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 10, 30), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 29), 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 28), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 27), 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 26), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                column: "Date",
                value: new DateOnly(2025, 10, 25));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 24), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 23), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 22), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 21), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 20), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 19), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 18), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 17), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 16), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 15), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 14), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 13), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 12), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 11), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 10), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 9), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 8), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 7), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 6), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 5), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 4), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 3), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 2), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 1), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 30), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 29), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 28), 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 27), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 26), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 25), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 24), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 23), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 41,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 22), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 21), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 20), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 44,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 19), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                column: "Date",
                value: new DateOnly(2025, 9, 18));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 17), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 16), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 15), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 14), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 13), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 12), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 11), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                column: "Date",
                value: new DateOnly(2025, 9, 10));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 9), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 8), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 7), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 6), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 5), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 4), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 3), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 2), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 1), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 31), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 30), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 29), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 28), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 27), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 26), 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 25), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 24), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 23), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 72,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 22), 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 21), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 20), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 19), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 18), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 17), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 16), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 79,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 15), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 14), 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 13), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 12), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 11), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 10), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 9), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 8), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 7), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 6), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 5), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 4), 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 3), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 92,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 8, 2), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 1), 8, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 31), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 30), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 29), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 28), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 27), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 26), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 25), 4, 3 });
        }
    }
}
