using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class initdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "344a58d6-175b-43d5-9ce2-0291d269f553", "AQAAAAIAAYagAAAAELJq/vgss3Eh7mR289gDjU+6VpxeeJSNZSsh9m9WZQAHpvn2CvLlWxGzI/SgwpPtxg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "739fb83c-acdd-4904-aa72-d0213ef2d4bb", "AQAAAAIAAYagAAAAEN5pBsawAJWzdLA3yov2gnxUF9JvknW5eN8eyLTuiGAG1u1pqa3h0h0/o/yyFWz7ug==" });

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

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2023, 12, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "date",
                value: new DateOnly(2023, 12, 31));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "979bc410-d416-43b1-8382-5306904afc21", "AQAAAAIAAYagAAAAEPxBGTvUsL8nJ1zyjDI40ZRe1QBs2fPIMQY54MBHCIbWuKQFLBv6vn8TqvuBV8caYg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "eda0c807-24d4-43dd-beb1-a08953cb8174", "AQAAAAIAAYagAAAAEEGpfojXYvWnLQt8v4S5EUx0oKCqAjtcDj++/00QjCYK5+Hf1NcxTmPCfx5nXFvCwg==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 39, DateTimeKind.Local).AddTicks(7242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7624));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7681));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7690));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7719));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7726));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7734));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7814));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7828));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7835));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7849));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7856));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7870));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7876));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7920));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7926));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7933));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7955));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7984));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(7999));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8013));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8095));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8103));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8116));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8123));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8137));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8173));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8236));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8250));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8258));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8265));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8279));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8286));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8293));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8351));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8358));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8365));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8379));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8394));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8401));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8415));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8422));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8470));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8479));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8486));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8542));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8549));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8605));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8613));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8620));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8635));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8648));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8676));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 9, 8, 23, 48, DateTimeKind.Local).AddTicks(8684));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2023, 12, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2023, 12, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2023, 12, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2023, 12, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2023, 12, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2023, 12, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2023, 12, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2023, 12, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2023, 12, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 11,
                column: "date",
                value: new DateOnly(2023, 12, 21));
        }
    }
}
