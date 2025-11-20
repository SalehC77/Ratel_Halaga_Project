using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class allowNullForWhatisupNumberInstudentdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MemorizationQuorum",
                table: "Student");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "49d7b55e-18de-4d47-9634-f971a4166261", "AQAAAAIAAYagAAAAECUX6VwSwnk8+TpTv9jS/SmdRZH3mxzBL+eNlTiT1KG6WDVj15DXUddV8rBXmGivbg==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3022));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3464));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3481));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3509));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3547));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3560));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3570));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3574));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3582));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3656));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3664));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3668));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3676));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3680));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3684));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3696));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3735));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3743));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3747));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3754));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3758));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3815));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3889));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3893));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3912));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3916));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3924));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3928));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3954));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3979));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(3999));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4003));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4007));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4011));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4026));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4042));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4045));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4049));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 19, 22, 14, 26, 723, DateTimeKind.Local).AddTicks(4061));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 12,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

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
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                column: "AttendanceStatus",
                value: 3);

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
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                column: "AttendanceStatus",
                value: 3);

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
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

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
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                column: "HalaqaId",
                value: 5);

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
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                column: "HalaqaId",
                value: 6);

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
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MemorizationQuorum",
                table: "Student",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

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
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(4572), "11 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5042), "12 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5056), "13 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5061), "14 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5065), "15 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5069), "16 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5073), "17 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5078), "18 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5119), "19 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5124), "20 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5129), "21 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5133), "22 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5137), "23 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5141), "24 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5146), "25 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5150), "26 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5177), "27 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5182), "28 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5186), "29 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5191), "10 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5215), "11 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5219), "12 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5223), "13 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5227), "14 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5232), "15 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5236), "16 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5240), "17 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5244), "18 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5248), "19 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5253), "20 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5257), "21 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5261), "22 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5285), "23 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5290), "24 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5294), "25 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5298), "26 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5302), "27 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5306), "28 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5311), "29 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5315), "10 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5319), "11 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5323), "12 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5327), "13 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5331), "14 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5355), "15 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5359), "16 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5363), "17 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5367), "18 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5372), "19 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5376), "20 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5380), "21 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5384), "22 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5389), "23 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5393), "24 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5397), "25 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5401), "26 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5429), "27 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5434), "28 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5438), "29 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5442), "10 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5446), "11 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5450), "12 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5455), "13 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5459), "14 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5463), "15 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5467), "16 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5471), "17 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5476), "18 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5501), "19 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5506), "20 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5510), "21 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5514), "22 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5518), "23 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5534), "24 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5538), "25 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5543), "26 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5547), "27 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5551), "28 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5555), "29 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5559), "10 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5583), "11 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5588), "12 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5592), "13 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5622), "14 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5626), "15 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5630), "16 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5634), "17 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5638), "18 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5653), "19 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5657), "20 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5662), "21 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5666), "22 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5670), "23 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5674), "24 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5679), "25 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5683), "26 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5687), "27 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5691), "28 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5695), "29 آية" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "CreatedAt", "MemorizationQuorum" },
                values: new object[] { new DateTime(2025, 11, 19, 22, 0, 3, 309, DateTimeKind.Local).AddTicks(5699), "10 آية" });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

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
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                column: "AttendanceStatus",
                value: 2);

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
                column: "AttendanceStatus",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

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
                column: "AttendanceStatus",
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
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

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
                column: "HalaqaId",
                value: 10);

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 21,
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 22,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                column: "AttendanceStatus",
                value: 2);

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
                column: "AttendanceStatus",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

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
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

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
                column: "HalaqaId",
                value: 5);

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
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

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
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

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
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                column: "AttendanceStatus",
                value: 3);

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
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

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
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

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
                column: "AttendanceStatus",
                value: 1);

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
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 83,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                column: "HalaqaId",
                value: 10);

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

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
    }
}
