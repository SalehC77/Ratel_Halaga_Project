using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class fix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Halaqa_AcademicYear_AcademicYearId",
                table: "Halaqa");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "PasswordHash" },
                values: new object[] { "f7a6d093-0dfe-429e-8d16-c73174d8ad9e", "admin@gmail.com", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEHomiUuDPOksK08j20KL6+9uKhtO4XjJ9En/1hxs2YJvXpBiqFXIXzN/Wjn2jw2Z1w==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "PasswordHash" },
                values: new object[] { "d2770bc1-9c95-4084-8cc6-5e9f441d72eb", "user@GMAIL.com", "USER@GMAIL.COM", "AQAAAAIAAYagAAAAEFgO7jWDlFS4EvKuMsbniYTo1RjTrnWsp135VPnEvl5kViZqkFaojc3rXDWbS7bKAw==" });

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

            migrationBuilder.AddForeignKey(
                name: "FK_Halaqa_AcademicYear_AcademicYearId",
                table: "Halaqa",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Halaqa_AcademicYear_AcademicYearId",
                table: "Halaqa");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "PasswordHash" },
                values: new object[] { "344a58d6-175b-43d5-9ce2-0291d269f553", "admin.com", "ADMIN.COM", "AQAAAAIAAYagAAAAELJq/vgss3Eh7mR289gDjU+6VpxeeJSNZSsh9m9WZQAHpvn2CvLlWxGzI/SgwpPtxg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail", "PasswordHash" },
                values: new object[] { "739fb83c-acdd-4904-aa72-d0213ef2d4bb", "user@example.com", "USER1@EXAMPLE.COM", "AQAAAAIAAYagAAAAEN5pBsawAJWzdLA3yov2gnxUF9JvknW5eN8eyLTuiGAG1u1pqa3h0h0/o/yyFWz7ug==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 886, DateTimeKind.Local).AddTicks(4153));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1586));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1593));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1597));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1639));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1643));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1646));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1649));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1652));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1658));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1662));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1665));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1669));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1695));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1702));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1708));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1721));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1724));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1746));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1772));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1775));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1798));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1801));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1804));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1826));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1856));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1859));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1862));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1865));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1868));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1872));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1894));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1904));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1907));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1923));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1930));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1933));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1952));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1961));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1964));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1967));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1975));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1978));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1981));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(1996));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2018));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2021));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2024));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2027));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2033));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2044));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2054));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 15, 53, 890, DateTimeKind.Local).AddTicks(2070));

            migrationBuilder.AddForeignKey(
                name: "FK_Halaqa_AcademicYear_AcademicYearId",
                table: "Halaqa",
                column: "AcademicYearId",
                principalTable: "AcademicYear",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
