using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addexamtablesupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "Exam",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "a44e0fc4-1891-40a1-aff4-5377589cc490", "AQAAAAIAAYagAAAAEOmcuBBB43GSMzZCrPpg4YC5tjGp1HTyjYnwLriXKsVQBY5u5gW6t9KIV/Evyitbqg==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "f27c1f63-5d00-448c-98e0-44ff9cc64a2d", "AQAAAAIAAYagAAAAEOQFWnMCfa1k5CukwJ6+DUWyhTqTs/RyPqwJBX2EHYdunW7dhxavkvzmRRSDYnAw/A==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(3909));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4435));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4456));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4459));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4505));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4509));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4512));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4515));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4518));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4524));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4527));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4538));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4541));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4561));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4568));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4591));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4597));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4639));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4642));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4648));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4658));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4661));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4664));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4667));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4676));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4696));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4702));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4710));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4713));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4726));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4729));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4762));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4772));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4775));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4798));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4824));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4830));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4849));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4852));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4855));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4862));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4894));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4900));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4912));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4915));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4918));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4924));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4928));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4934));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4941));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 44, 21, 997, DateTimeKind.Local).AddTicks(4945));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                column: "HalaqaId",
                value: 3);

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
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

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
                column: "HalaqaId",
                value: 2);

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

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
                value: 4);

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
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 32,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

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
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 54,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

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
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                column: "HalaqaId",
                value: 5);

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
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 73,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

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
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 84,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                column: "AttendanceStatus",
                value: 3);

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
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Exam",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "257716df-e834-45af-b597-5dd68d98bf0a", "AQAAAAIAAYagAAAAEEjOlaPPrFd1njvnavOfGUIdBFjDvOr4XD5NkViZmwz1tS4i0BknCSBUHEOrv3odiA==" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "01c8aed4-9a07-40aa-89ea-ab779686d606", "AQAAAAIAAYagAAAAEGFntfdTaJH11RG7fvqJkdu7gMKhF6bTi4u6MgXj1gkki1ELU7l+HSo/7er8kwHgAQ==" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(2663));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3598));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3686));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3733));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3739));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3799));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3833));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3875));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3897));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(3917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4021));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4029));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4047));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4066));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4231));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4244));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4251));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4317));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4323));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4335));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4341));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4353));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4370));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4388));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4423));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4430));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4436));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4442));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4454));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4460));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4473));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4479));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4485));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4491));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4538));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4544));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4556));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4568));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4603));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4666));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4685));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4691));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4704));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4710));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4724));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4737));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4744));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4784));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "Id",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 22, 1, 32, 15, 172, DateTimeKind.Local).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 3,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 5,
                column: "HalaqaId",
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
                values: new object[] { 1, 4 });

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
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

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
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 13,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 18,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 3 });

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
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 27,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 31,
                column: "HalaqaId",
                value: 9);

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
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 34,
                column: "HalaqaId",
                value: 7);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 36,
                column: "HalaqaId",
                value: 10);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 37,
                column: "HalaqaId",
                value: 8);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 38,
                column: "HalaqaId",
                value: 4);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 39,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 45,
                column: "HalaqaId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 51,
                column: "HalaqaId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 8 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 53,
                column: "HalaqaId",
                value: 2);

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 56,
                column: "HalaqaId",
                value: 8);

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
                values: new object[] { 1, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 62,
                column: "HalaqaId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 2 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 9 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 7 });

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 78,
                column: "HalaqaId",
                value: 9);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 79,
                column: "HalaqaId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 6 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 1 });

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
                value: 7);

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
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 7 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 87,
                column: "AttendanceStatus",
                value: 1);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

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
                values: new object[] { 3, 1 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 5 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 9 });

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
                values: new object[] { 3, 9 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 3 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 97,
                column: "HalaqaId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 2, 4 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 3, 10 });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId" },
                values: new object[] { 1, 1 });
        }
    }
}
