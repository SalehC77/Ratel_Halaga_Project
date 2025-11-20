using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class allowNullForWhatisupNumberInstudent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WhatsUpNumber",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "f41bbdb8-0dd6-4b17-9a5b-a0452200dc6e", "AQAAAAIAAYagAAAAEEEA3/Z4wXsbZXQCK/GzN2rSrGRw9xsmvKmZfBYag2pPGDiqbNsOwB3nY2DxKlLYAg==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(4572));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5042));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5056));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5061));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5065));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5069));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5119));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5133));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5137));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5141));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5177));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5182));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5186));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5191));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5236));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5253));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5261));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5285));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5311));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5319));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5323));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5355));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5363));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5367));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5384));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5397));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5401));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5438));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5442));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5450));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5455));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5459));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5476));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5506));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5518));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5538));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5543));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5551));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5559));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5583));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5638));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5653));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5657));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5662));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5666));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5674));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5687));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5691));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5695));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5699));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "AttendanceStatus",
                value: 1);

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
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                column: "HalaqaId",
                value: 4);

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
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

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
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                column: "HalaqaId",
                value: 1);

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
                values: new object[] { 2, 6 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WhatsUpNumber",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "9530c450-6af4-4a5e-94fb-29ea2812314b", "AQAAAAIAAYagAAAAEEJhIlQldN9N4WgA5fRMBFoX/gT1T9kpEN08DcXuIquqgaq1e4ZCK9g08ojf4VkGaQ==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(8901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9255));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9258));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9261));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9264));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9278));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9308));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9318));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9330));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9333));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9365));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9368));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9371));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9380));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9383));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9386));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9409));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9412));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9415));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9418));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9437));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9440));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9443));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9449));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9476));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9479));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9503));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9506));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9509));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9512));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9523));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9526));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9529));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9546));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9549));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9552));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9558));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9561));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9564));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9567));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9570));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9573));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9595));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9610));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9613));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9616));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9648));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9654));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9656));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9663));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9668));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9671));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9674));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9677));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9680));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9686));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9689));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9695));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9701));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 21, 53, 15, 3, DateTimeKind.Local).AddTicks(9704));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                column: "HalaqaId",
                value: 8);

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
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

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
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });
        }
    }
}
