using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class ddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 1,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة النور", "صباحي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 2,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الفرقان", "مسائي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 3,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الإيمان", "صباحي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 4,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الهدى", "مسائي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 5,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الفلاح", "صباحي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 6,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة التقوى", "مسائي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 7,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة البر", "صباحي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 8,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الإحسان", "مسائي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 9,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الصديق", "صباحي" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 10,
                columns: new[] { "Name", "Period" },
                values: new object[] { "حلقة الفاروق", "مسائي" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 1,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "الناس", "الذاريات", "المستوى الأول" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 2,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "ق", "الشعراء", "المستوى الثاني" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 3,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "الفرقان", "الرعد", "المستوى الثالث" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 4,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "يوسف", "الأنعام", "المستوى الرابع" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 5,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "المائدة", "الفاتحة", "المستوى الخامس" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 1,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �����", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 2,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 3,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 4,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �����", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 5,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� ������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 6,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� ������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 7,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� ����", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 8,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 9,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� ������", "�����" });

            migrationBuilder.UpdateData(
                table: "Halaqa",
                keyColumn: "HalaqaID",
                keyValue: 10,
                columns: new[] { "Name", "Period" },
                values: new object[] { "���� �������", "�����" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 1,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "�����", "��������", "������� �����" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 2,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "�", "�������", "������� ������" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 3,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "�������", "�����", "������� ������" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 4,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "����", "�������", "������� ������" });

            migrationBuilder.UpdateData(
                table: "MemorizationPath",
                keyColumn: "PathID",
                keyValue: 5,
                columns: new[] { "MemorizeFrom", "MemorizeTo", "Name" },
                values: new object[] { "�������", "�������", "������� ������" });
        }
    }
}
