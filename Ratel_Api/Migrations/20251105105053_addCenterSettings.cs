using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class addCenterSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropIndex(
                name: "IX_AppreciationAndGrades_GradeTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499);

            migrationBuilder.DeleteData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500);

            migrationBuilder.DropColumn(
                name: "FromPage",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "ToPage",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "GradeTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.RenameColumn(
                name: "Appreciation",
                table: "DailyMemorization",
                newName: "AppreciationName");

            migrationBuilder.AddColumn<string>(
                name: "StudentName",
                table: "Student",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Surah",
                table: "DailyMemorization",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "DailyMemorization",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AppreciationID",
                table: "DailyMemorization",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "BaseScore",
                table: "DailyMemorization",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FinalScore",
                table: "DailyMemorization",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FromSurah",
                table: "DailyMemorization",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Penalty",
                table: "DailyMemorization",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ToSurah",
                table: "DailyMemorization",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<decimal>(
                name: "MinimumScore",
                table: "AppreciationAndGrades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "MaximumScore",
                table: "AppreciationAndGrades",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "GradesTypeID",
                table: "AppreciationAndGrades",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CenterSetting",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SettingName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CenterSetting", x => x.ID);
                });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 100m, 95m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 94m, 90m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 89m, 80m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 79m, 70m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 69m, 60m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 100m, 98m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 84m, 75m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 90m, 85m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 95m, 90m });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "GradesTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { null, 79m, 70m });

            migrationBuilder.InsertData(
                table: "CenterSetting",
                columns: new[] { "ID", "SettingName", "Value" },
                values: new object[,]
                {
                    { 1, "DailyMemorization.BaseScore", 10.0m },
                    { 2, "DailyReview.BaseScore", 5.0m },
                    { 3, "Exam.BaseScore", 20.0m }
                });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 79m, 243, 21m, 246 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 72m, 288, 28m, 290 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 77m, 124, 23m, 125 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 306, 6m, 308 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 77m, 340, 23m, 341 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 84m, 233, 16m, 236 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 495, 6m, 497 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 74m, 3, 26m, 4 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 242, 9m, 244 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 72m, 299, 28m, 300 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 17, 9m, 19 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 75m, 338, 25m, 339 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 81, 28m, 83 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 85m, 463, 15m, 465 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 98m, 34, 2m, 37 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 99m, 485, 1m, 488 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 59, 6m, 61 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 92m, 212, 8m, 214 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 157, 19m, 160 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 132, 22m, 133 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 205, 9m, 206 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 450, 10m, 451 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 146, 25m, 148 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 80m, 204, 20m, 205 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 89m, 363, 11m, 365 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 82m, 406, 18m, 409 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 447, 6m, 450 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 81m, 71, 19m, 73 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 89m, 162, 11m, 163 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 82m, 103, 18m, 104 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 312, 27m, 314 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 84m, 125, 16m, 127 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 455, 25m, 458 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 486, 9m, 488 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 19, 9m, 20 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 94, 12m, 96 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 77m, 323, 23m, 325 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 92m, 318, 8m, 321 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 98m, 351, 2m, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 77m, 30, 23m, 33 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 146, 24m, 149 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 79m, 474, 21m, 476 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 84m, 196, 16m, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 102, 25m, 103 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 187, 9m, 190 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 183, 11m, 186 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 96m, 34, 4m, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 99m, 440, 1m, 441 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 89m, 24, 11m, 27 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 307, 12m, 310 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 96m, 101, 4m, 104 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 276, 9m, 279 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 411, 7m, 412 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 135, 10m, 136 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 267, 22m, 269 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 306, 11m, 307 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 491, 19m, 494 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 498, 22m, 500 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 188, 27m, 190 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 426, 10m, 427 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 97m, 415, 3m, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 84m, 428, 16m, 430 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 83m, 164, 17m, 165 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 73m, 51, 27m, 53 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 279, 23m, 281 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 72m, 480, 28m, 481 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 85m, 435, 15m, 436 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 82m, 408, 18m, 409 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 76m, 40, 24m, 41 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 70m, 161, 30m, 162 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 273, 11m, 276 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 87m, 360, 13m, 361 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 32, 10m, 33 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 14, 25m, 15 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 72m, 410, 28m, 412 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 82m, 228, 18m, 230 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 225, 12m, 227 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 471, 5m, 473 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 97m, 34, 3m, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 92m, 415, 8m, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 72m, 213, 28m, 215 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 74m, 196, 26m, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 147, 22m, 150 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 87m, 352, 13m, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 318, 0m, 321 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 385, 11m, 388 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 76m, 217, 24m, 218 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 221, 22m, 224 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 73, 16m, 75 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 99m, 299, 1m, 302 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 432, 27m, 435 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 97m, 390, 3m, 392 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 384, 14m, 387 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 93, 5m, 95 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 169, 14m, 170 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 94m, 367, 6m, 370 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 72m, 425, 28m, 427 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 61, 24m, 64 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 380, 17m, 382 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 100m, 349, 0m, 352 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 96m, 291, 4m, 293 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 364, 24m, 365 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 96m, 24, 4m, 26 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 416, 17m, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 92m, 220, 8m, 221 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 81m, 385, 19m, 387 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 99m, 97, 1m, 100 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 345, 0m, 346 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 195, 25m, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 86m, 245, 14m, 246 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 11, 25m, 13 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 96m, 439, 4m, 442 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 78m, 183, 22m, 185 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 451, 0m, 454 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 191, 10m, 194 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 81m, 371, 19m, 372 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 413, 14m, 414 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 77m, 197, 23m, 200 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 99m, 154, 1m, 157 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 483, 5m, 486 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 70m, 184, 30m, 185 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 93m, 237, 7m, 239 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 80m, 347, 20m, 349 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 34, 5m, 36 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 46, 11m, 49 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 360, 6m, 363 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 82m, 459, 18m, 460 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 96m, 434, 4m, 436 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 456, 6m, 457 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 223, 14m, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 71m, 130, 29m, 132 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 472, 6m, 475 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 84m, 207, 16m, 209 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 75m, 360, 25m, 363 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 79m, 36, 21m, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 82m, 36, 18m, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 263, 10m, 264 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 83m, 239, 17m, 242 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 370, 27m, 372 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 36, 12m, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 26, 11m, 27 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 92m, 184, 8m, 187 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 374, 0m, 376 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 71m, 180, 29m, 181 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 316, 12m, 317 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 99m, 147, 1m, 150 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 82m, 14, 18m, 17 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 70m, 459, 30m, 461 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 351, 27m, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 45, 6m, 46 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 83m, 451, 17m, 453 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 96m, 435, 4m, 438 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 81m, 464, 19m, 466 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 154, 5m, 157 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 74m, 33, 26m, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 85m, 110, 15m, 112 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 80m, 335, 20m, 336 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 91m, 173, 9m, 174 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 7, 12m, 8 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 156, 5m, 159 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 71m, 422, 29m, 424 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 208, 10m, 211 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 163,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 95m, 208, 5m, 209 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 164,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 77m, 38, 23m, 39 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 165,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 79m, 79, 21m, 80 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 166,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 98m, 262, 2m, 263 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 359, 14m, 361 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 168,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 91m, 281, 9m, 282 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 169,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 302, 5m, 304 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 170,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 75m, 211, 25m, 213 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 171,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 204, 14m, 206 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 172,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 233, 27m, 236 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 71m, 197, 29m, 199 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 174,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 76m, 37, 24m, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 84m, 5, 16m, 8 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 430, 10m, 432 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 92m, 493, 8m, 494 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 88m, 303, 12m, 305 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 97m, 268, 3m, 270 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 93m, 244, 7m, 247 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 428, 13m, 429 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, 100m, 70m, 176, 30m, 178 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 92m, 21, 8m, 24 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 224, 0m, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, 100m, 87m, 431, 13m, 432 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 100m, 225, 0m, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 46, 27m, 48 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 36, 14m, 37 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 100m, 136, 0m, 138 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 86m, 484, 14m, 487 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 74m, 69, 26m, 72 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 90m, 291, 10m, 293 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 73m, 418, 27m, 421 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 88m, 23, 12m, 26 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 3, "جيد", 100m, 79m, 294, 21m, 296 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 100m, 347, 0m, 349 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 2, "جيد جدًا", 100m, 89m, 15, 11m, 16 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 90m, 270, 10m, 273 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "AppreciationID", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, 100m, 95m, 99, 5m, 101 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "AppreciationID", "AppreciationName", "BaseScore", "FinalScore", "FromSurah", "Penalty", "ToSurah" },
                values: new object[] { 1, "ممتاز", 100m, 94m, 129, 6m, 132 });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1496), "أحمد محمد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1858), "محمد علي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1870), "علي سعيد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1877), "خالد حسن" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1912), "يوسف إبراهيم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1934), "سليمان حماد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1938), "حسن عبدالله" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1942), "عمر خالد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1946), "حمزة محمود" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1955), "ريان ناصر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1958), "عمر سامي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1962), "زياد رائد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1966), "باسل فهد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1970), "طارق سمير" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1993), "سعيد يحيى" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(1997), "نادر كمال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2000), "ماهر ربيع" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2004), "مجد وائل" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2008), "فارس جمال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2012), "مازن عماد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2016), "أيمن خالد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2034), "شادي لطفي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2039), "قاسم هاني" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2043), "حميد فرحان" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2063), "طارق نور" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2067), "مروان سليم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2071), "رائد كاظم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2075), "نبيل عاطف" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2080), "طارق مصطفى" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2083), "زهير أيمن" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2088), "فهد وهّاب" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2092), "نواف خليل" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2096), "جواد لطفي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2110), "صالح عزيز" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2130), "ياسر مروان" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2134), "أيمن راضي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2138), "رفيق توفيق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2142), "أنس قيس" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2146), "سعد رمزي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2150), "مراد شاكر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2154), "كريم مرسي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2158), "وليد شهاب" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2161), "علاء نادر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2165), "نبيل أيوب" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2169), "عادل ياسر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2193), "حازم ربيع" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2197), "عدنان فوزي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2200), "ريان فؤاد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2204), "زياد ربيع" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2208), "سامي بشير" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2212), "بلال قاسم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2216), "رامي سليم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2219), "زياد عادل" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2223), "قاسم سيف" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2227), "كامل منير" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2247), "زين العابدين" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2275), "مصطفى نصر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2279), "منصور جميل" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2283), "عدي حسان" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2287), "جمال توفيق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2291), "مؤمن فؤاد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2295), "حميد بلال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2298), "طارق نوح" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2302), "نزار رهام" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2306), "سعدي جابر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2328), "ريان عامر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2332), "ناصر كمال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2336), "ساري ثابت" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2340), "مؤنس جلال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2343), "منيب ربيع" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2347), "كامل وسيم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2351), "سلیم جمال" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2355), "بدر علي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2359), "يوسف نديم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2363), "وائل بشار" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2384), "سليم داود" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2388), "يوسف ناصر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2392), "عدي رفيق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2396), "حيدر عمار" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2400), "تهامي ماهر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2404), "عز الدين" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2423), "صهيب محمود" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2427), "قيس هاشم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2431), "عبد الرحيم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2435), "نور الدين" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2455), "فتحي علي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2458), "غسان كامل" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2462), "زياد ماهر" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2466), "حسان فايز" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2470), "أسامة رفعت" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2474), "لطفي صادق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2478), "معتز وديع" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2482), "مهند رعد" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2486), "رامي توفيق" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2489), "مؤمن صلاح" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2501), "بشير رفاعي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2505), "إياد قندي" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2509), "عابد نزار" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2513), "نزار كريم" });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                columns: new[] { "CreatedAt", "StudentName" },
                values: new object[] { new DateTime(2025, 11, 5, 2, 50, 50, 368, DateTimeKind.Local).AddTicks(2517), "مختار جابر" });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 11, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 11, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 10, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 7, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                column: "date",
                value: new DateOnly(2025, 10, 10));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 4, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 9, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 3, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 4, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 8, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 4, new DateOnly(2025, 7, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 7, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 7, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 6, new DateOnly(2025, 7, 28) });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 4), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 3), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 11, 2), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 11, 1), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 31), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 30), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 29), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 28), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 27), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 26), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 25), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 24), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 23), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 22), 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 21), 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 20), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                column: "Date",
                value: new DateOnly(2025, 10, 19));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 18), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 17), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 16), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 15), 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 14), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 13), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 12), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 11), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 10), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 9), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 8), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 7), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 6), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 5), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 4), 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 3), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 2), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 1), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 30), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 29), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 28), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 27), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 26), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 41,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 25), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 24), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 23), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 44,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 9, 22), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 21), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 20), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 19), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 18), 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 17), 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 16), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 15), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 14), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 13), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 12), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 11), 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 10), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 9), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 8), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 7), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 6), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 5), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 4), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 3), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 2), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 1), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 31), 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 30), 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 29), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 28), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 27), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 26), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 72,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 25), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 24), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 23), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 22), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 21), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 20), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 19), 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 79,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 18), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 17), 7, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 16), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 15), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 14), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 13), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 12), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 11), 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 10), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 9), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 8), 7, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 7), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 6), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 92,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 5), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 4), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 3), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 2), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 1), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 31), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 30), 6, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 29), 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 28), 5, 2 });

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_GradesTypeID",
                table: "AppreciationAndGrades",
                column: "GradesTypeID");

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradesTypeID",
                table: "AppreciationAndGrades",
                column: "GradesTypeID",
                principalTable: "GradesType",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropTable(
                name: "CenterSetting");

            migrationBuilder.DropIndex(
                name: "IX_AppreciationAndGrades_GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.DropColumn(
                name: "StudentName",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "AppreciationID",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "BaseScore",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "FinalScore",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "FromSurah",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "Penalty",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "ToSurah",
                table: "DailyMemorization");

            migrationBuilder.DropColumn(
                name: "GradesTypeID",
                table: "AppreciationAndGrades");

            migrationBuilder.RenameColumn(
                name: "AppreciationName",
                table: "DailyMemorization",
                newName: "Appreciation");

            migrationBuilder.AlterColumn<string>(
                name: "Surah",
                table: "DailyMemorization",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "DailyMemorization",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "FromPage",
                table: "DailyMemorization",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ToPage",
                table: "DailyMemorization",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MinimumScore",
                table: "AppreciationAndGrades",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "MaximumScore",
                table: "AppreciationAndGrades",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "GradeTypeID",
                table: "AppreciationAndGrades",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 1,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 1, 100, 95 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 2,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 2, 94, 90 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 3,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 3, 89, 80 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 4,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 4, 79, 70 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 5,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 5, 69, 60 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 6,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 7, 100, 98 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 7,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 8, 84, 75 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 8,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 3, 90, 85 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 9,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 2, 95, 90 });

            migrationBuilder.UpdateData(
                table: "AppreciationAndGrades",
                keyColumn: "ID",
                keyValue: 10,
                columns: new[] { "GradeTypeID", "MaximumScore", "MinimumScore" },
                values: new object[] { 4, 79, 70 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 243, 246 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 288, 290 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 124, 125 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 306, 308 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 340, 341 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 233, 236 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 495, 497 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 3, 4 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 242, 244 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 299, 300 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 17, 19 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 338, 339 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 81, 83 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 463, 465 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 34, 37 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 485, 488 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 59, 61 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 212, 214 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 157, 160 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 132, 133 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 205, 206 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 450, 451 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 146, 148 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 204, 205 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 363, 365 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 406, 409 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 447, 450 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 71, 73 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 162, 163 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 103, 104 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 312, 314 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 125, 127 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 455, 458 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 486, 488 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 19, 20 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 94, 96 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 323, 325 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 318, 321 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 351, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 30, 33 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 146, 149 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 474, 476 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 196, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 102, 103 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 187, 190 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 183, 186 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 34, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 440, 441 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 24, 27 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 307, 310 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 101, 104 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 276, 279 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 411, 412 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 135, 136 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 267, 269 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 306, 307 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 491, 494 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 498, 500 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 188, 190 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 426, 427 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 415, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 428, 430 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 164, 165 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 51, 53 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 279, 281 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 480, 481 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 435, 436 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 408, 409 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 69,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 40, 41 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 70,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 161, 162 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 71,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 273, 276 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 72,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 360, 361 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 73,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 32, 33 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 74,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 14, 15 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 75,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 410, 412 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 76,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 228, 230 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 77,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 225, 227 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 78,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 471, 473 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 79,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 34, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 80,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 415, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 81,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 213, 215 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 82,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 196, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 83,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 147, 150 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 84,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 352, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 85,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 318, 321 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 86,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 385, 388 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 87,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 217, 218 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 88,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 221, 224 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 89,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 73, 75 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 90,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 299, 302 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 91,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 432, 435 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 92,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 390, 392 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 93,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 384, 387 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 94,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 93, 95 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 95,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 169, 170 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 96,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 367, 370 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 97,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 425, 427 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 98,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 61, 64 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 99,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 380, 382 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 100,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 349, 352 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 101,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 291, 293 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 102,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 364, 365 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 103,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 24, 26 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 104,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 416, 418 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 105,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 220, 221 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 106,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 385, 387 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 107,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 97, 100 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 108,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 345, 346 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 109,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 195, 197 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 110,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 245, 246 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 111,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 11, 13 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 112,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 439, 442 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 113,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 183, 185 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 114,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 451, 454 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 115,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 191, 194 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 116,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 371, 372 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 117,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 413, 414 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 118,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 197, 200 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 119,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 154, 157 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 120,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 483, 486 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 121,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 184, 185 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 122,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 237, 239 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 123,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 347, 349 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 124,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 34, 36 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 125,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 46, 49 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 126,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 360, 363 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 127,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 459, 460 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 128,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 434, 436 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 129,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 456, 457 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 130,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 223, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 131,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 130, 132 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 132,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 472, 475 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 133,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 207, 209 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 134,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 360, 363 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 135,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 36, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 136,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 36, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 137,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 263, 264 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 138,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 239, 242 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 139,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 370, 372 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 140,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 36, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 141,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 26, 27 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 142,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 184, 187 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 143,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 374, 376 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 144,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 180, 181 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 145,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 316, 317 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 146,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 147, 150 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 147,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 14, 17 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 148,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 459, 461 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 149,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 351, 354 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 150,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 45, 46 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 151,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 451, 453 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 152,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 435, 438 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 153,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 464, 466 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 154,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 154, 157 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 155,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 33, 35 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 156,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 110, 112 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 157,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 335, 336 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 158,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 173, 174 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 159,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 7, 8 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 160,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 156, 159 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 161,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 422, 424 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 162,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 208, 211 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 163,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 208, 209 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 164,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 38, 39 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 165,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 79, 80 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 166,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 262, 263 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 167,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 359, 361 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 168,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 281, 282 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 169,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 302, 304 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 170,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 211, 213 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 171,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 204, 206 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 172,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 233, 236 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 173,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 197, 199 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 174,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 37, 38 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 175,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 5, 8 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 176,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 430, 432 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 177,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 493, 494 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 178,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 303, 305 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 179,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 268, 270 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 180,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 244, 247 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 181,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 428, 429 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 182,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 176, 178 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 183,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 21, 24 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 184,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 224, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 185,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 431, 432 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 186,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 225, 226 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 187,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 46, 48 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 188,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 36, 37 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 189,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 136, 138 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 190,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 484, 487 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 191,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 69, 72 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 192,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 291, 293 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 193,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 418, 421 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 194,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 23, 26 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 195,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 294, 296 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 196,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد جدًا", 347, 349 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 197,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "ممتاز", 15, 16 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 198,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "جيد", 270, 273 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 199,
                columns: new[] { "FromPage", "ToPage" },
                values: new object[] { 99, 101 });

            migrationBuilder.UpdateData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 200,
                columns: new[] { "Appreciation", "FromPage", "ToPage" },
                values: new object[] { "مقبول", 129, 132 });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(1730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2098));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2133));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2136));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2142));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2145));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2172));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2175));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2178));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2181));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2185));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2188));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2208));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2211));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2217));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2220));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2226));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2259));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2262));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2269));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2272));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2277));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2281));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2284));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2320));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2323));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2326));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2332));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2336));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2338));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2345));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2348));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2351));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2367));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2371));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2376));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2380));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2383));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2386));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2395));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2398));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2415));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2418));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2440));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2443));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2450));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2456));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2459));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2480));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2483));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2486));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2489));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2498));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2501));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2504));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2527));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2530));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2533));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2536));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2542));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2548));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2551));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2558));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2591));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2594));

            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "StudentID", "BeginOfMemorize", "CreatedAt", "CurrentEducationalLevel", "CurrentMemorizedJuz", "EducationalQualification", "HalaqaID", "MemorizationQuorum", "ParentID", "PersonId" },
                values: new object[,]
                {
                    { 101, "سورة القارعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2597), "الابتدائية", 2, "صف 6", 1, "11 آية", 1, 1 },
                    { 102, "سورة التكاثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2600), "الابتدائية", 3, "صف 1", 2, "12 آية", 2, 2 },
                    { 103, "سورة العصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2603), "الابتدائية", 4, "صف 2", 3, "13 آية", 3, 3 },
                    { 104, "سورة الهمزة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2606), "الابتدائية", 5, "صف 3", 4, "14 آية", 4, 4 },
                    { 105, "سورة الفيل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2622), "الابتدائية", 1, "صف 4", 5, "15 آية", 5, 5 },
                    { 106, "سورة قريش", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2634), "الابتدائية", 2, "صف 5", 6, "16 آية", 6, 6 },
                    { 107, "سورة الماعون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2637), "الابتدائية", 3, "صف 6", 7, "17 آية", 7, 7 },
                    { 108, "سورة الكوثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2640), "الابتدائية", 4, "صف 1", 8, "18 آية", 8, 8 },
                    { 109, "سورة الكافرون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2643), "الابتدائية", 5, "صف 2", 9, "19 آية", 9, 9 },
                    { 110, "سورة النصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2646), "الابتدائية", 1, "صف 3", 10, "20 آية", 10, 10 },
                    { 111, "سورة المسد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2649), "الابتدائية", 2, "صف 4", 1, "21 آية", 11, 11 },
                    { 112, "سورة الإخلاص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2652), "الابتدائية", 3, "صف 5", 2, "22 آية", 12, 12 },
                    { 113, "سورة الفلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2655), "الابتدائية", 4, "صف 6", 3, "23 آية", 13, 13 },
                    { 114, "سورة الناس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2658), "الابتدائية", 5, "صف 1", 4, "24 آية", 14, 14 },
                    { 115, "سورة الفاتحة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2661), "الابتدائية", 1, "صف 2", 5, "25 آية", 15, 15 },
                    { 116, "سورة البقرة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2677), "الابتدائية", 2, "صف 3", 6, "26 آية", 16, 16 },
                    { 117, "سورة آل عمران", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2681), "الابتدائية", 3, "صف 4", 7, "27 آية", 17, 17 },
                    { 118, "سورة النساء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2684), "الابتدائية", 4, "صف 5", 8, "28 آية", 18, 18 },
                    { 119, "سورة المائدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2695), "الابتدائية", 5, "صف 6", 9, "29 آية", 19, 19 },
                    { 120, "سورة الأنعام", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2698), "الابتدائية", 1, "صف 1", 10, "10 آية", 20, 20 },
                    { 121, "سورة الأعراف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2701), "الابتدائية", 2, "صف 2", 1, "11 آية", 21, 21 },
                    { 122, "سورة الأنفال", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2704), "الابتدائية", 3, "صف 3", 2, "12 آية", 22, 22 },
                    { 123, "سورة التوبة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2707), "الابتدائية", 4, "صف 4", 3, "13 آية", 23, 23 },
                    { 124, "سورة يونس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2716), "الابتدائية", 5, "صف 5", 4, "14 آية", 24, 24 },
                    { 125, "سورة هود", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2719), "الابتدائية", 1, "صف 6", 5, "15 آية", 25, 25 },
                    { 126, "سورة يوسف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2722), "الابتدائية", 2, "صف 1", 6, "16 آية", 26, 26 },
                    { 127, "سورة الرعد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2725), "الابتدائية", 3, "صف 2", 7, "17 آية", 27, 27 },
                    { 128, "سورة إبراهيم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2742), "الابتدائية", 4, "صف 3", 8, "18 آية", 28, 28 },
                    { 129, "سورة الحجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2746), "الابتدائية", 5, "صف 4", 9, "19 آية", 29, 29 },
                    { 130, "سورة النحل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2749), "الابتدائية", 1, "صف 5", 10, "20 آية", 30, 30 },
                    { 131, "سورة الإسراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2752), "الابتدائية", 2, "صف 6", 1, "21 آية", 31, 31 },
                    { 132, "سورة الكهف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2755), "الابتدائية", 3, "صف 1", 2, "22 آية", 32, 32 },
                    { 133, "سورة مريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2757), "الابتدائية", 4, "صف 2", 3, "23 آية", 33, 33 },
                    { 134, "سورة طه", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2760), "الابتدائية", 5, "صف 3", 4, "24 آية", 34, 34 },
                    { 135, "سورة الأنبياء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2764), "الابتدائية", 1, "صف 4", 5, "25 آية", 35, 35 },
                    { 136, "سورة الحج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2767), "الابتدائية", 2, "صف 5", 6, "26 آية", 36, 36 },
                    { 137, "سورة المؤمنون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2770), "الابتدائية", 3, "صف 6", 7, "27 آية", 37, 37 },
                    { 138, "سورة النور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2773), "الابتدائية", 4, "صف 1", 8, "28 آية", 38, 38 },
                    { 139, "سورة الفرقان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2793), "الابتدائية", 5, "صف 2", 9, "29 آية", 39, 39 },
                    { 140, "سورة الشعراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2796), "الابتدائية", 1, "صف 3", 10, "10 آية", 40, 40 },
                    { 141, "سورة النمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2799), "الابتدائية", 2, "صف 4", 1, "11 آية", 41, 41 },
                    { 142, "سورة القصص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2802), "الابتدائية", 3, "صف 5", 2, "12 آية", 42, 42 },
                    { 143, "سورة العنكبوت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2805), "الابتدائية", 4, "صف 6", 3, "13 آية", 43, 43 },
                    { 144, "سورة الروم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2808), "الابتدائية", 5, "صف 1", 4, "14 آية", 44, 44 },
                    { 145, "سورة لقمان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2811), "الابتدائية", 1, "صف 2", 5, "15 آية", 45, 45 },
                    { 146, "سورة السجدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2814), "الابتدائية", 2, "صف 3", 6, "16 آية", 46, 46 },
                    { 147, "سورة الأحزاب", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2817), "الابتدائية", 3, "صف 4", 7, "17 آية", 47, 47 },
                    { 148, "سورة سبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2820), "الابتدائية", 4, "صف 5", 8, "18 آية", 48, 48 },
                    { 149, "سورة فاطر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2823), "الابتدائية", 5, "صف 6", 9, "19 آية", 49, 49 },
                    { 150, "سورة يس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2839), "الابتدائية", 1, "صف 1", 10, "20 آية", 50, 50 },
                    { 151, "سورة الصافات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2843), "الابتدائية", 2, "صف 2", 1, "21 آية", 51, 51 },
                    { 152, "سورة ص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2846), "الابتدائية", 3, "صف 3", 2, "22 آية", 52, 52 },
                    { 153, "سورة الزمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2849), "الابتدائية", 4, "صف 4", 3, "23 آية", 53, 53 },
                    { 154, "سورة غافر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2852), "الابتدائية", 5, "صف 5", 4, "24 آية", 54, 54 },
                    { 155, "سورة فصلت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2855), "الابتدائية", 1, "صف 6", 5, "25 آية", 55, 55 },
                    { 156, "سورة الشورى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2858), "الابتدائية", 2, "صف 1", 6, "26 آية", 56, 56 },
                    { 157, "سورة الزخرف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2861), "الابتدائية", 3, "صف 2", 7, "27 آية", 57, 57 },
                    { 158, "سورة الدخان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2864), "الابتدائية", 4, "صف 3", 8, "28 آية", 58, 58 },
                    { 159, "سورة الجاثية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2867), "الابتدائية", 5, "صف 4", 9, "29 آية", 59, 59 },
                    { 160, "سورة الأحقاف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2870), "الابتدائية", 1, "صف 5", 10, "10 آية", 60, 60 },
                    { 161, "سورة محمد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2886), "الابتدائية", 2, "صف 6", 1, "11 آية", 61, 61 },
                    { 162, "سورة الفتح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2889), "الابتدائية", 3, "صف 1", 2, "12 آية", 62, 62 },
                    { 163, "سورة الحجرات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2892), "الابتدائية", 4, "صف 2", 3, "13 آية", 63, 63 },
                    { 164, "سورة ق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2895), "الابتدائية", 5, "صف 3", 4, "14 آية", 64, 64 },
                    { 165, "سورة الذاريات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2898), "الابتدائية", 1, "صف 4", 5, "15 آية", 65, 65 },
                    { 166, "سورة الطور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2901), "الابتدائية", 2, "صف 5", 6, "16 آية", 66, 66 },
                    { 167, "سورة النجم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2904), "الإعدادية", 3, "صف 6", 7, "17 آية", 67, 67 },
                    { 168, "سورة القمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2907), "الإعدادية", 4, "صف 1", 8, "18 آية", 68, 68 },
                    { 169, "سورة الرحمن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2910), "الإعدادية", 5, "صف 2", 9, "19 آية", 69, 69 },
                    { 170, "سورة الواقعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2914), "الإعدادية", 1, "صف 3", 10, "20 آية", 70, 70 },
                    { 171, "سورة الحديد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2917), "الإعدادية", 2, "صف 4", 1, "21 آية", 71, 71 },
                    { 172, "سورة المجادلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2933), "الإعدادية", 3, "صف 5", 2, "22 آية", 72, 72 },
                    { 173, "سورة الحشر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2953), "الإعدادية", 4, "صف 6", 3, "23 آية", 73, 73 },
                    { 174, "سورة الممتحنة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2956), "الإعدادية", 5, "صف 1", 4, "24 آية", 74, 74 },
                    { 175, "سورة الصف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2959), "الإعدادية", 1, "صف 2", 5, "25 آية", 75, 75 },
                    { 176, "سورة الجمعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2962), "الإعدادية", 2, "صف 3", 6, "26 آية", 76, 76 },
                    { 177, "سورة المنافقون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2965), "الإعدادية", 3, "صف 4", 7, "27 آية", 77, 77 },
                    { 178, "سورة التغابن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2968), "الإعدادية", 4, "صف 5", 8, "28 آية", 78, 78 },
                    { 179, "سورة الطلاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2971), "الإعدادية", 5, "صف 6", 9, "29 آية", 79, 79 },
                    { 180, "سورة التحريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2974), "الإعدادية", 1, "صف 1", 10, "10 آية", 80, 80 },
                    { 181, "سورة الملك", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2977), "الإعدادية", 2, "صف 2", 1, "11 آية", 81, 81 },
                    { 182, "سورة القلم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2980), "الإعدادية", 3, "صف 3", 2, "12 آية", 82, 82 },
                    { 183, "سورة الحاقة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(2997), "الإعدادية", 4, "صف 4", 3, "13 آية", 83, 83 },
                    { 184, "سورة المعارج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3000), "الإعدادية", 5, "صف 5", 4, "14 آية", 84, 84 },
                    { 185, "سورة نوح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3003), "الإعدادية", 1, "صف 6", 5, "15 آية", 85, 85 },
                    { 186, "سورة الجن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3006), "الإعدادية", 2, "صف 1", 6, "16 آية", 86, 86 },
                    { 187, "سورة المزمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3009), "الإعدادية", 3, "صف 2", 7, "17 آية", 87, 87 },
                    { 188, "سورة المدثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3012), "الإعدادية", 4, "صف 3", 8, "18 آية", 88, 88 },
                    { 189, "سورة القيامة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3015), "الإعدادية", 5, "صف 4", 9, "19 آية", 89, 89 },
                    { 190, "سورة الإنسان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3018), "الإعدادية", 1, "صف 5", 10, "20 آية", 90, 90 },
                    { 191, "سورة المرسلات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3024), "الإعدادية", 2, "صف 6", 1, "21 آية", 91, 91 },
                    { 192, "سورة النبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3027), "الإعدادية", 3, "صف 1", 2, "22 آية", 92, 92 },
                    { 193, "سورة النازعات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3030), "الإعدادية", 4, "صف 2", 3, "23 آية", 93, 93 },
                    { 194, "سورة عبس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3047), "الإعدادية", 5, "صف 3", 4, "24 آية", 94, 94 },
                    { 195, "سورة التكوير", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3050), "الإعدادية", 1, "صف 4", 5, "25 آية", 95, 95 },
                    { 196, "سورة الانفطار", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3053), "الإعدادية", 2, "صف 5", 6, "26 آية", 96, 96 },
                    { 197, "سورة المطففين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3056), "الإعدادية", 3, "صف 6", 7, "27 آية", 97, 97 },
                    { 198, "سورة الانشقاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3059), "الإعدادية", 4, "صف 1", 8, "28 آية", 98, 98 },
                    { 199, "سورة البروج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3062), "الإعدادية", 5, "صف 2", 9, "29 آية", 99, 99 },
                    { 200, "سورة الطارق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3066), "الإعدادية", 1, "صف 3", 10, "10 آية", 100, 100 },
                    { 201, "سورة الأعلى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3069), "الإعدادية", 2, "صف 4", 1, "11 آية", 1, 1 },
                    { 202, "سورة الغاشية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3072), "الإعدادية", 3, "صف 5", 2, "12 آية", 2, 2 },
                    { 203, "سورة الفجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3075), "الإعدادية", 4, "صف 6", 3, "13 آية", 3, 3 },
                    { 204, "سورة البلد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3078), "الإعدادية", 5, "صف 1", 4, "14 آية", 4, 4 },
                    { 205, "سورة الشمس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3104), "الإعدادية", 1, "صف 2", 5, "15 آية", 5, 5 },
                    { 206, "سورة الليل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3107), "الإعدادية", 2, "صف 3", 6, "16 آية", 6, 6 },
                    { 207, "سورة الضحى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3110), "الإعدادية", 3, "صف 4", 7, "17 آية", 7, 7 },
                    { 208, "سورة الشرح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3113), "الإعدادية", 4, "صف 5", 8, "18 آية", 8, 8 },
                    { 209, "سورة التين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3116), "الإعدادية", 5, "صف 6", 9, "19 آية", 9, 9 },
                    { 210, "سورة العلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3119), "الإعدادية", 1, "صف 1", 10, "20 آية", 10, 10 },
                    { 211, "سورة القدر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3122), "الإعدادية", 2, "صف 2", 1, "21 آية", 11, 11 },
                    { 212, "سورة البينة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3125), "الإعدادية", 3, "صف 3", 2, "22 آية", 12, 12 },
                    { 213, "سورة الزلزلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3128), "الإعدادية", 4, "صف 4", 3, "23 آية", 13, 13 },
                    { 214, "سورة العاديات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3132), "الإعدادية", 5, "صف 5", 4, "24 آية", 14, 14 },
                    { 215, "سورة القارعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3135), "الإعدادية", 1, "صف 6", 5, "25 آية", 15, 15 },
                    { 216, "سورة التكاثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3151), "الإعدادية", 2, "صف 1", 6, "26 آية", 16, 16 },
                    { 217, "سورة العصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3154), "الإعدادية", 3, "صف 2", 7, "27 آية", 17, 17 },
                    { 218, "سورة الهمزة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3157), "الإعدادية", 4, "صف 3", 8, "28 آية", 18, 18 },
                    { 219, "سورة الفيل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3160), "الإعدادية", 5, "صف 4", 9, "29 آية", 19, 19 },
                    { 220, "سورة قريش", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3163), "الإعدادية", 1, "صف 5", 10, "10 آية", 20, 20 },
                    { 221, "سورة الماعون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3166), "الإعدادية", 2, "صف 6", 1, "11 آية", 21, 21 },
                    { 222, "سورة الكوثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3169), "الإعدادية", 3, "صف 1", 2, "12 آية", 22, 22 },
                    { 223, "سورة الكافرون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3179), "الإعدادية", 4, "صف 2", 3, "13 آية", 23, 23 },
                    { 224, "سورة النصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3183), "الإعدادية", 5, "صف 3", 4, "14 آية", 24, 24 },
                    { 225, "سورة المسد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3186), "الإعدادية", 1, "صف 4", 5, "15 آية", 25, 25 },
                    { 226, "سورة الإخلاص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3189), "الإعدادية", 2, "صف 5", 6, "16 آية", 26, 26 },
                    { 227, "سورة الفلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3215), "الإعدادية", 3, "صف 6", 7, "17 آية", 27, 27 },
                    { 228, "سورة الناس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3218), "الإعدادية", 4, "صف 1", 8, "18 آية", 28, 28 },
                    { 229, "سورة الفاتحة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3221), "الإعدادية", 5, "صف 2", 9, "19 آية", 29, 29 },
                    { 230, "سورة البقرة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3224), "الإعدادية", 1, "صف 3", 10, "20 آية", 30, 30 },
                    { 231, "سورة آل عمران", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3227), "الإعدادية", 2, "صف 4", 1, "21 آية", 31, 31 },
                    { 232, "سورة النساء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3230), "الإعدادية", 3, "صف 5", 2, "22 آية", 32, 32 },
                    { 233, "سورة المائدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3233), "الإعدادية", 4, "صف 6", 3, "23 آية", 33, 33 },
                    { 234, "سورة الأنعام", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3236), "الإعدادية", 5, "صف 1", 4, "24 آية", 34, 34 },
                    { 235, "سورة الأعراف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3239), "الإعدادية", 1, "صف 2", 5, "25 آية", 35, 35 },
                    { 236, "سورة الأنفال", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3242), "الإعدادية", 2, "صف 3", 6, "26 آية", 36, 36 },
                    { 237, "سورة التوبة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3245), "الإعدادية", 3, "صف 4", 7, "27 آية", 37, 37 },
                    { 238, "سورة يونس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3259), "الإعدادية", 4, "صف 5", 8, "28 آية", 38, 38 },
                    { 239, "سورة هود", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3276), "الإعدادية", 5, "صف 6", 9, "29 آية", 39, 39 },
                    { 240, "سورة يوسف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3279), "الإعدادية", 1, "صف 1", 10, "10 آية", 40, 40 },
                    { 241, "سورة الرعد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3282), "الإعدادية", 2, "صف 2", 1, "11 آية", 41, 41 },
                    { 242, "سورة إبراهيم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3285), "الإعدادية", 3, "صف 3", 2, "12 آية", 42, 42 },
                    { 243, "سورة الحجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3288), "الإعدادية", 4, "صف 4", 3, "13 آية", 43, 43 },
                    { 244, "سورة النحل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3291), "الإعدادية", 5, "صف 5", 4, "14 آية", 44, 44 },
                    { 245, "سورة الإسراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3294), "الإعدادية", 1, "صف 6", 5, "15 آية", 45, 45 },
                    { 246, "سورة الكهف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3297), "الإعدادية", 2, "صف 1", 6, "16 آية", 46, 46 },
                    { 247, "سورة مريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3300), "الإعدادية", 3, "صف 2", 7, "17 آية", 47, 47 },
                    { 248, "سورة طه", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3303), "الإعدادية", 4, "صف 3", 8, "18 آية", 48, 48 },
                    { 249, "سورة الأنبياء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3306), "الإعدادية", 5, "صف 4", 9, "19 آية", 49, 49 },
                    { 250, "سورة الحج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3337), "الإعدادية", 1, "صف 5", 10, "20 آية", 50, 50 },
                    { 251, "سورة المؤمنون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3340), "الإعدادية", 2, "صف 6", 1, "21 آية", 51, 51 },
                    { 252, "سورة النور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3343), "الإعدادية", 3, "صف 1", 2, "22 آية", 52, 52 },
                    { 253, "سورة الفرقان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3347), "الإعدادية", 4, "صف 2", 3, "23 آية", 53, 53 },
                    { 254, "سورة الشعراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3350), "الإعدادية", 5, "صف 3", 4, "24 آية", 54, 54 },
                    { 255, "سورة النمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3353), "الإعدادية", 1, "صف 4", 5, "25 آية", 55, 55 },
                    { 256, "سورة القصص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3356), "الإعدادية", 2, "صف 5", 6, "26 آية", 56, 56 },
                    { 257, "سورة العنكبوت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3359), "الإعدادية", 3, "صف 6", 7, "27 آية", 57, 57 },
                    { 258, "سورة الروم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3362), "الإعدادية", 4, "صف 1", 8, "28 آية", 58, 58 },
                    { 259, "سورة لقمان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3365), "الإعدادية", 5, "صف 2", 9, "29 آية", 59, 59 },
                    { 260, "سورة السجدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3368), "الإعدادية", 1, "صف 3", 10, "10 آية", 60, 60 },
                    { 261, "سورة الأحزاب", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3385), "الإعدادية", 2, "صف 4", 1, "11 آية", 61, 61 },
                    { 262, "سورة سبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3388), "الإعدادية", 3, "صف 5", 2, "12 آية", 62, 62 },
                    { 263, "سورة فاطر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3391), "الإعدادية", 4, "صف 6", 3, "13 آية", 63, 63 },
                    { 264, "سورة يس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3394), "الإعدادية", 5, "صف 1", 4, "14 آية", 64, 64 },
                    { 265, "سورة الصافات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3397), "الإعدادية", 1, "صف 2", 5, "15 آية", 65, 65 },
                    { 266, "سورة ص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3400), "الإعدادية", 2, "صف 3", 6, "16 آية", 66, 66 },
                    { 267, "سورة الزمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3403), "الإعدادية", 3, "صف 4", 7, "17 آية", 67, 67 },
                    { 268, "سورة غافر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3406), "الإعدادية", 4, "صف 5", 8, "18 آية", 68, 68 },
                    { 269, "سورة فصلت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3409), "الإعدادية", 5, "صف 6", 9, "19 آية", 69, 69 },
                    { 270, "سورة الشورى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3412), "الإعدادية", 1, "صف 1", 10, "20 آية", 70, 70 },
                    { 271, "سورة الزخرف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3415), "الإعدادية", 2, "صف 2", 1, "21 آية", 71, 71 },
                    { 272, "سورة الدخان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3432), "الإعدادية", 3, "صف 3", 2, "22 آية", 72, 72 },
                    { 273, "سورة الجاثية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3435), "الإعدادية", 4, "صف 4", 3, "23 آية", 73, 73 },
                    { 274, "سورة الأحقاف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3438), "الإعدادية", 5, "صف 5", 4, "24 آية", 74, 74 },
                    { 275, "سورة محمد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3441), "الإعدادية", 1, "صف 6", 5, "25 آية", 75, 75 },
                    { 276, "سورة الفتح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3444), "الإعدادية", 2, "صف 1", 6, "26 آية", 76, 76 },
                    { 277, "سورة الحجرات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3447), "الإعدادية", 3, "صف 2", 7, "27 آية", 77, 77 },
                    { 278, "سورة ق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3450), "الإعدادية", 4, "صف 3", 8, "28 آية", 78, 78 },
                    { 279, "سورة الذاريات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3453), "الإعدادية", 5, "صف 4", 9, "29 آية", 79, 79 },
                    { 280, "سورة الطور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3456), "الإعدادية", 1, "صف 5", 10, "10 آية", 80, 80 },
                    { 281, "سورة النجم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3467), "الإعدادية", 2, "صف 6", 1, "11 آية", 81, 81 },
                    { 282, "سورة القمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3470), "الإعدادية", 3, "صف 1", 2, "12 آية", 82, 82 },
                    { 283, "سورة الرحمن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3500), "الإعدادية", 4, "صف 2", 3, "13 آية", 83, 83 },
                    { 284, "سورة الواقعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3503), "الإعدادية", 5, "صف 3", 4, "14 آية", 84, 84 },
                    { 285, "سورة الحديد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3506), "الإعدادية", 1, "صف 4", 5, "15 آية", 85, 85 },
                    { 286, "سورة المجادلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3509), "الإعدادية", 2, "صف 5", 6, "16 آية", 86, 86 },
                    { 287, "سورة الحشر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3512), "الإعدادية", 3, "صف 6", 7, "17 آية", 87, 87 },
                    { 288, "سورة الممتحنة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3516), "الإعدادية", 4, "صف 1", 8, "18 آية", 88, 88 },
                    { 289, "سورة الصف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3518), "الإعدادية", 5, "صف 2", 9, "19 آية", 89, 89 },
                    { 290, "سورة الجمعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3522), "الإعدادية", 1, "صف 3", 10, "20 آية", 90, 90 },
                    { 291, "سورة المنافقون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3524), "الإعدادية", 2, "صف 4", 1, "21 آية", 91, 91 },
                    { 292, "سورة التغابن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3527), "الإعدادية", 3, "صف 5", 2, "22 آية", 92, 92 },
                    { 293, "سورة الطلاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3530), "الإعدادية", 4, "صف 6", 3, "23 آية", 93, 93 },
                    { 294, "سورة التحريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3547), "الإعدادية", 5, "صف 1", 4, "24 آية", 94, 94 },
                    { 295, "سورة الملك", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3550), "الإعدادية", 1, "صف 2", 5, "25 آية", 95, 95 },
                    { 296, "سورة القلم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3553), "الإعدادية", 2, "صف 3", 6, "26 آية", 96, 96 },
                    { 297, "سورة الحاقة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3556), "الإعدادية", 3, "صف 4", 7, "27 آية", 97, 97 },
                    { 298, "سورة المعارج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3559), "الإعدادية", 4, "صف 5", 8, "28 آية", 98, 98 },
                    { 299, "سورة نوح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3562), "الإعدادية", 5, "صف 6", 9, "29 آية", 99, 99 },
                    { 300, "سورة الجن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3565), "الإعدادية", 1, "صف 1", 10, "10 آية", 100, 100 },
                    { 301, "سورة المزمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3568), "الإعدادية", 2, "صف 2", 1, "11 آية", 1, 1 },
                    { 302, "سورة المدثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3571), "الإعدادية", 3, "صف 3", 2, "12 آية", 2, 2 },
                    { 303, "سورة القيامة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3574), "الإعدادية", 4, "صف 4", 3, "13 آية", 3, 3 },
                    { 304, "سورة الإنسان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3577), "الإعدادية", 5, "صف 5", 4, "14 آية", 4, 4 },
                    { 305, "سورة المرسلات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3594), "الإعدادية", 1, "صف 6", 5, "15 آية", 5, 5 },
                    { 306, "سورة النبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3597), "الإعدادية", 2, "صف 1", 6, "16 آية", 6, 6 },
                    { 307, "سورة النازعات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3600), "الإعدادية", 3, "صف 2", 7, "17 آية", 7, 7 },
                    { 308, "سورة عبس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3603), "الإعدادية", 4, "صف 3", 8, "18 آية", 8, 8 },
                    { 309, "سورة التكوير", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3606), "الإعدادية", 5, "صف 4", 9, "19 آية", 9, 9 },
                    { 310, "سورة الانفطار", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3609), "الإعدادية", 1, "صف 5", 10, "20 آية", 10, 10 },
                    { 311, "سورة المطففين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3612), "الإعدادية", 2, "صف 6", 1, "21 آية", 11, 11 },
                    { 312, "سورة الانشقاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3615), "الإعدادية", 3, "صف 1", 2, "22 آية", 12, 12 },
                    { 313, "سورة البروج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3618), "الإعدادية", 4, "صف 2", 3, "23 آية", 13, 13 },
                    { 314, "سورة الطارق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3621), "الإعدادية", 5, "صف 3", 4, "24 آية", 14, 14 },
                    { 315, "سورة الأعلى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3624), "الإعدادية", 1, "صف 4", 5, "25 آية", 15, 15 },
                    { 316, "سورة الغاشية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3641), "الإعدادية", 2, "صف 5", 6, "26 آية", 16, 16 },
                    { 317, "سورة الفجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3644), "الإعدادية", 3, "صف 6", 7, "27 آية", 17, 17 },
                    { 318, "سورة البلد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3647), "الإعدادية", 4, "صف 1", 8, "28 آية", 18, 18 },
                    { 319, "سورة الشمس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3650), "الإعدادية", 5, "صف 2", 9, "29 آية", 19, 19 },
                    { 320, "سورة الليل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3653), "الإعدادية", 1, "صف 3", 10, "10 آية", 20, 20 },
                    { 321, "سورة الضحى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3657), "الإعدادية", 2, "صف 4", 1, "11 آية", 21, 21 },
                    { 322, "سورة الشرح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3660), "الإعدادية", 3, "صف 5", 2, "12 آية", 22, 22 },
                    { 323, "سورة التين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3663), "الإعدادية", 4, "صف 6", 3, "13 آية", 23, 23 },
                    { 324, "سورة العلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3666), "الإعدادية", 5, "صف 1", 4, "14 آية", 24, 24 },
                    { 325, "سورة القدر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3669), "الإعدادية", 1, "صف 2", 5, "15 آية", 25, 25 },
                    { 326, "سورة البينة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3672), "الإعدادية", 2, "صف 3", 6, "16 آية", 26, 26 },
                    { 327, "سورة الزلزلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3688), "الإعدادية", 3, "صف 4", 7, "17 آية", 27, 27 },
                    { 328, "سورة العاديات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3691), "الإعدادية", 4, "صف 5", 8, "18 آية", 28, 28 },
                    { 329, "سورة القارعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3694), "الإعدادية", 5, "صف 6", 9, "19 آية", 29, 29 },
                    { 330, "سورة التكاثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3697), "الإعدادية", 1, "صف 1", 10, "20 آية", 30, 30 },
                    { 331, "سورة العصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3700), "الإعدادية", 2, "صف 2", 1, "21 آية", 31, 31 },
                    { 332, "سورة الهمزة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3703), "الإعدادية", 3, "صف 3", 2, "22 آية", 32, 32 },
                    { 333, "سورة الفيل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3706), "الإعدادية", 4, "صف 4", 3, "23 آية", 33, 33 },
                    { 334, "سورة قريش", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3709), "الثانوية", 5, "صف 5", 4, "24 آية", 34, 34 },
                    { 335, "سورة الماعون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3734), "الثانوية", 1, "صف 6", 5, "25 آية", 35, 35 },
                    { 336, "سورة الكوثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3737), "الثانوية", 2, "صف 1", 6, "26 آية", 36, 36 },
                    { 337, "سورة الكافرون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3740), "الثانوية", 3, "صف 2", 7, "27 آية", 37, 37 },
                    { 338, "سورة النصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3757), "الثانوية", 4, "صف 3", 8, "28 آية", 38, 38 },
                    { 339, "سورة المسد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3760), "الثانوية", 5, "صف 4", 9, "29 آية", 39, 39 },
                    { 340, "سورة الإخلاص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3763), "الثانوية", 1, "صف 5", 10, "10 آية", 40, 40 },
                    { 341, "سورة الفلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3766), "الثانوية", 2, "صف 6", 1, "11 آية", 41, 41 },
                    { 342, "سورة الناس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3769), "الثانوية", 3, "صف 1", 2, "12 آية", 42, 42 },
                    { 343, "سورة الفاتحة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3772), "الثانوية", 4, "صف 2", 3, "13 آية", 43, 43 },
                    { 344, "سورة البقرة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3775), "الثانوية", 5, "صف 3", 4, "14 آية", 44, 44 },
                    { 345, "سورة آل عمران", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3778), "الثانوية", 1, "صف 4", 5, "15 آية", 45, 45 },
                    { 346, "سورة النساء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3781), "الثانوية", 2, "صف 5", 6, "16 آية", 46, 46 },
                    { 347, "سورة المائدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3784), "الثانوية", 3, "صف 6", 7, "17 آية", 47, 47 },
                    { 348, "سورة الأنعام", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3787), "الثانوية", 4, "صف 1", 8, "18 آية", 48, 48 },
                    { 349, "سورة الأعراف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3790), "الثانوية", 5, "صف 2", 9, "19 آية", 49, 49 },
                    { 350, "سورة الأنفال", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3809), "الثانوية", 1, "صف 3", 10, "20 آية", 50, 50 },
                    { 351, "سورة التوبة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3812), "الثانوية", 2, "صف 4", 1, "21 آية", 51, 51 },
                    { 352, "سورة يونس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3815), "الثانوية", 3, "صف 5", 2, "22 آية", 52, 52 },
                    { 353, "سورة هود", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3818), "الثانوية", 4, "صف 6", 3, "23 آية", 53, 53 },
                    { 354, "سورة يوسف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3821), "الثانوية", 5, "صف 1", 4, "24 آية", 54, 54 },
                    { 355, "سورة الرعد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3824), "الثانوية", 1, "صف 2", 5, "25 آية", 55, 55 },
                    { 356, "سورة إبراهيم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3827), "الثانوية", 2, "صف 3", 6, "26 آية", 56, 56 },
                    { 357, "سورة الحجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3830), "الثانوية", 3, "صف 4", 7, "27 آية", 57, 57 },
                    { 358, "سورة النحل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3833), "الثانوية", 4, "صف 5", 8, "28 آية", 58, 58 },
                    { 359, "سورة الإسراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3836), "الثانوية", 5, "صف 6", 9, "29 آية", 59, 59 },
                    { 360, "سورة الكهف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3839), "الثانوية", 1, "صف 1", 10, "10 آية", 60, 60 },
                    { 361, "سورة مريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3856), "الثانوية", 2, "صف 2", 1, "11 آية", 61, 61 },
                    { 362, "سورة طه", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3859), "الثانوية", 3, "صف 3", 2, "12 آية", 62, 62 },
                    { 363, "سورة الأنبياء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3863), "الثانوية", 4, "صف 4", 3, "13 آية", 63, 63 },
                    { 364, "سورة الحج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3866), "الثانوية", 5, "صف 5", 4, "14 آية", 64, 64 },
                    { 365, "سورة المؤمنون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3869), "الثانوية", 1, "صف 6", 5, "15 آية", 65, 65 },
                    { 366, "سورة النور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3872), "الثانوية", 2, "صف 1", 6, "16 آية", 66, 66 },
                    { 367, "سورة الفرقان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3885), "الثانوية", 3, "صف 2", 7, "17 آية", 67, 67 },
                    { 368, "سورة الشعراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3888), "الثانوية", 4, "صف 3", 8, "18 آية", 68, 68 },
                    { 369, "سورة النمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3891), "الثانوية", 5, "صف 4", 9, "19 آية", 69, 69 },
                    { 370, "سورة القصص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3894), "الثانوية", 1, "صف 5", 10, "20 آية", 70, 70 },
                    { 371, "سورة العنكبوت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3898), "الثانوية", 2, "صف 6", 1, "21 آية", 71, 71 },
                    { 372, "سورة الروم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3914), "الثانوية", 3, "صف 1", 2, "22 آية", 72, 72 },
                    { 373, "سورة لقمان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3917), "الثانوية", 4, "صف 2", 3, "23 آية", 73, 73 },
                    { 374, "سورة السجدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3920), "الثانوية", 5, "صف 3", 4, "24 آية", 74, 74 },
                    { 375, "سورة الأحزاب", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3923), "الثانوية", 1, "صف 4", 5, "25 آية", 75, 75 },
                    { 376, "سورة سبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3926), "الثانوية", 2, "صف 5", 6, "26 آية", 76, 76 },
                    { 377, "سورة فاطر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3929), "الثانوية", 3, "صف 6", 7, "27 آية", 77, 77 },
                    { 378, "سورة يس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3933), "الثانوية", 4, "صف 1", 8, "28 آية", 78, 78 },
                    { 379, "سورة الصافات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3936), "الثانوية", 5, "صف 2", 9, "29 آية", 79, 79 },
                    { 380, "سورة ص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3939), "الثانوية", 1, "صف 3", 10, "10 آية", 80, 80 },
                    { 381, "سورة الزمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3942), "الثانوية", 2, "صف 4", 1, "11 آية", 81, 81 },
                    { 382, "سورة غافر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3945), "الثانوية", 3, "صف 5", 2, "12 آية", 82, 82 },
                    { 383, "سورة فصلت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3965), "الثانوية", 4, "صف 6", 3, "13 آية", 83, 83 },
                    { 384, "سورة الشورى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3968), "الثانوية", 5, "صف 1", 4, "14 آية", 84, 84 },
                    { 385, "سورة الزخرف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3971), "الثانوية", 1, "صف 2", 5, "15 آية", 85, 85 },
                    { 386, "سورة الدخان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3974), "الثانوية", 2, "صف 3", 6, "16 آية", 86, 86 },
                    { 387, "سورة الجاثية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3977), "الثانوية", 3, "صف 4", 7, "17 آية", 87, 87 },
                    { 388, "سورة الأحقاف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3989), "الثانوية", 4, "صف 5", 8, "18 آية", 88, 88 },
                    { 389, "سورة محمد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3992), "الثانوية", 5, "صف 6", 9, "19 آية", 89, 89 },
                    { 390, "سورة الفتح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3995), "الثانوية", 1, "صف 1", 10, "20 آية", 90, 90 },
                    { 391, "سورة الحجرات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(3998), "الثانوية", 2, "صف 2", 1, "21 آية", 91, 91 },
                    { 392, "سورة ق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4001), "الثانوية", 3, "صف 3", 2, "22 آية", 92, 92 },
                    { 393, "سورة الذاريات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4004), "الثانوية", 4, "صف 4", 3, "23 آية", 93, 93 },
                    { 394, "سورة الطور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4021), "الثانوية", 5, "صف 5", 4, "24 آية", 94, 94 },
                    { 395, "سورة النجم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4024), "الثانوية", 1, "صف 6", 5, "25 آية", 95, 95 },
                    { 396, "سورة القمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4027), "الثانوية", 2, "صف 1", 6, "26 آية", 96, 96 },
                    { 397, "سورة الرحمن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4030), "الثانوية", 3, "صف 2", 7, "27 آية", 97, 97 },
                    { 398, "سورة الواقعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4033), "الثانوية", 4, "صف 3", 8, "28 آية", 98, 98 },
                    { 399, "سورة الحديد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4036), "الثانوية", 5, "صف 4", 9, "29 آية", 99, 99 },
                    { 400, "سورة المجادلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4040), "الثانوية", 1, "صف 5", 10, "10 آية", 100, 100 },
                    { 401, "سورة الحشر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4043), "الثانوية", 2, "صف 6", 1, "11 آية", 1, 1 },
                    { 402, "سورة الممتحنة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4047), "الثانوية", 3, "صف 1", 2, "12 آية", 2, 2 },
                    { 403, "سورة الصف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4049), "الثانوية", 4, "صف 2", 3, "13 آية", 3, 3 },
                    { 404, "سورة الجمعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4052), "الثانوية", 5, "صف 3", 4, "14 آية", 4, 4 },
                    { 405, "سورة المنافقون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4069), "الثانوية", 1, "صف 4", 5, "15 آية", 5, 5 },
                    { 406, "سورة التغابن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4072), "الثانوية", 2, "صف 5", 6, "16 آية", 6, 6 },
                    { 407, "سورة الطلاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4076), "الثانوية", 3, "صف 6", 7, "17 آية", 7, 7 },
                    { 408, "سورة التحريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4079), "الثانوية", 4, "صف 1", 8, "18 آية", 8, 8 },
                    { 409, "سورة الملك", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4082), "الثانوية", 5, "صف 2", 9, "19 آية", 9, 9 },
                    { 410, "سورة القلم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4085), "الثانوية", 1, "صف 3", 10, "20 آية", 10, 10 },
                    { 411, "سورة الحاقة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4088), "الثانوية", 2, "صف 4", 1, "21 آية", 11, 11 },
                    { 412, "سورة المعارج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4091), "الثانوية", 3, "صف 5", 2, "22 آية", 12, 12 },
                    { 413, "سورة نوح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4093), "الثانوية", 4, "صف 6", 3, "23 آية", 13, 13 },
                    { 414, "سورة الجن", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4096), "الثانوية", 5, "صف 1", 4, "24 آية", 14, 14 },
                    { 415, "سورة المزمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4099), "الثانوية", 1, "صف 2", 5, "25 آية", 15, 15 },
                    { 416, "سورة المدثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4125), "الثانوية", 2, "صف 3", 6, "26 آية", 16, 16 },
                    { 417, "سورة القيامة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4129), "الثانوية", 3, "صف 4", 7, "27 آية", 17, 17 },
                    { 418, "سورة الإنسان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4132), "الثانوية", 4, "صف 5", 8, "28 آية", 18, 18 },
                    { 419, "سورة المرسلات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4135), "الثانوية", 5, "صف 6", 9, "29 آية", 19, 19 },
                    { 420, "سورة النبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4138), "الثانوية", 1, "صف 1", 10, "10 آية", 20, 20 },
                    { 421, "سورة النازعات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4141), "الثانوية", 2, "صف 2", 1, "11 آية", 21, 21 },
                    { 422, "سورة عبس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4144), "الثانوية", 3, "صف 3", 2, "12 آية", 22, 22 },
                    { 423, "سورة التكوير", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4147), "الثانوية", 4, "صف 4", 3, "13 آية", 23, 23 },
                    { 424, "سورة الانفطار", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4150), "الثانوية", 5, "صف 5", 4, "14 آية", 24, 24 },
                    { 425, "سورة المطففين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4153), "الثانوية", 1, "صف 6", 5, "15 آية", 25, 25 },
                    { 426, "سورة الانشقاق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4156), "الثانوية", 2, "صف 1", 6, "16 آية", 26, 26 },
                    { 427, "سورة البروج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4173), "الثانوية", 3, "صف 2", 7, "17 آية", 27, 27 },
                    { 428, "سورة الطارق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4176), "الثانوية", 4, "صف 3", 8, "18 آية", 28, 28 },
                    { 429, "سورة الأعلى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4179), "الثانوية", 5, "صف 4", 9, "19 آية", 29, 29 },
                    { 430, "سورة الغاشية", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4182), "الثانوية", 1, "صف 5", 10, "20 آية", 30, 30 },
                    { 431, "سورة الفجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4185), "الثانوية", 2, "صف 6", 1, "21 آية", 31, 31 },
                    { 432, "سورة البلد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4188), "الثانوية", 3, "صف 1", 2, "22 آية", 32, 32 },
                    { 433, "سورة الشمس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4191), "الثانوية", 4, "صف 2", 3, "23 آية", 33, 33 },
                    { 434, "سورة الليل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4197), "الثانوية", 5, "صف 3", 4, "24 آية", 34, 34 },
                    { 435, "سورة الضحى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4200), "الثانوية", 1, "صف 4", 5, "25 آية", 35, 35 },
                    { 436, "سورة الشرح", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4203), "الثانوية", 2, "صف 5", 6, "26 آية", 36, 36 },
                    { 437, "سورة التين", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4206), "الثانوية", 3, "صف 6", 7, "27 آية", 37, 37 },
                    { 438, "سورة العلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4223), "الثانوية", 4, "صف 1", 8, "28 آية", 38, 38 },
                    { 439, "سورة القدر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4227), "الثانوية", 5, "صف 2", 9, "29 آية", 39, 39 },
                    { 440, "سورة البينة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4230), "الثانوية", 1, "صف 3", 10, "10 آية", 40, 40 },
                    { 441, "سورة الزلزلة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4233), "الثانوية", 2, "صف 4", 1, "11 آية", 41, 41 },
                    { 442, "سورة العاديات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4244), "الثانوية", 3, "صف 5", 2, "12 آية", 42, 42 },
                    { 443, "سورة القارعة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4247), "الثانوية", 4, "صف 6", 3, "13 آية", 43, 43 },
                    { 444, "سورة التكاثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4250), "الثانوية", 5, "صف 1", 4, "14 آية", 44, 44 },
                    { 445, "سورة العصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4253), "الثانوية", 1, "صف 2", 5, "15 آية", 45, 45 },
                    { 446, "سورة الهمزة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4256), "الثانوية", 2, "صف 3", 6, "16 آية", 46, 46 },
                    { 447, "سورة الفيل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4259), "الثانوية", 3, "صف 4", 7, "17 آية", 47, 47 },
                    { 448, "سورة قريش", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4262), "الثانوية", 4, "صف 5", 8, "18 آية", 48, 48 },
                    { 449, "سورة الماعون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4280), "الثانوية", 5, "صف 6", 9, "19 آية", 49, 49 },
                    { 450, "سورة الكوثر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4284), "الثانوية", 1, "صف 1", 10, "20 آية", 50, 50 },
                    { 451, "سورة الكافرون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4287), "الثانوية", 2, "صف 2", 1, "21 آية", 51, 51 },
                    { 452, "سورة النصر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4290), "الثانوية", 3, "صف 3", 2, "22 آية", 52, 52 },
                    { 453, "سورة المسد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4293), "الثانوية", 4, "صف 4", 3, "23 آية", 53, 53 },
                    { 454, "سورة الإخلاص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4296), "الثانوية", 5, "صف 5", 4, "24 آية", 54, 54 },
                    { 455, "سورة الفلق", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4299), "الثانوية", 1, "صف 6", 5, "25 آية", 55, 55 },
                    { 456, "سورة الناس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4302), "الثانوية", 2, "صف 1", 6, "26 آية", 56, 56 },
                    { 457, "سورة الفاتحة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4305), "الثانوية", 3, "صف 2", 7, "27 آية", 57, 57 },
                    { 458, "سورة البقرة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4308), "الثانوية", 4, "صف 3", 8, "28 آية", 58, 58 },
                    { 459, "سورة آل عمران", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4311), "الثانوية", 5, "صف 4", 9, "29 آية", 59, 59 },
                    { 460, "سورة النساء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4314), "الثانوية", 1, "صف 5", 10, "10 آية", 60, 60 },
                    { 461, "سورة المائدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4331), "الثانوية", 2, "صف 6", 1, "11 آية", 61, 61 },
                    { 462, "سورة الأنعام", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4334), "الثانوية", 3, "صف 1", 2, "12 آية", 62, 62 },
                    { 463, "سورة الأعراف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4337), "الثانوية", 4, "صف 2", 3, "13 آية", 63, 63 },
                    { 464, "سورة الأنفال", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4340), "الثانوية", 5, "صف 3", 4, "14 آية", 64, 64 },
                    { 465, "سورة التوبة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4356), "الثانوية", 1, "صف 4", 5, "15 آية", 65, 65 },
                    { 466, "سورة يونس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4359), "الثانوية", 2, "صف 5", 6, "16 آية", 66, 66 },
                    { 467, "سورة هود", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4362), "الثانوية", 3, "صف 6", 7, "17 آية", 67, 67 },
                    { 468, "سورة يوسف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4365), "الثانوية", 4, "صف 1", 8, "18 آية", 68, 68 },
                    { 469, "سورة الرعد", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4368), "الثانوية", 5, "صف 2", 9, "19 آية", 69, 69 },
                    { 470, "سورة إبراهيم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4371), "الثانوية", 1, "صف 3", 10, "20 آية", 70, 70 },
                    { 471, "سورة الحجر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4374), "الثانوية", 2, "صف 4", 1, "21 آية", 71, 71 },
                    { 472, "سورة النحل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4390), "الثانوية", 3, "صف 5", 2, "22 آية", 72, 72 },
                    { 473, "سورة الإسراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4393), "الثانوية", 4, "صف 6", 3, "23 آية", 73, 73 },
                    { 474, "سورة الكهف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4396), "الثانوية", 5, "صف 1", 4, "24 آية", 74, 74 },
                    { 475, "سورة مريم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4399), "الثانوية", 1, "صف 2", 5, "25 آية", 75, 75 },
                    { 476, "سورة طه", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4402), "الثانوية", 2, "صف 3", 6, "26 آية", 76, 76 },
                    { 477, "سورة الأنبياء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4405), "الثانوية", 3, "صف 4", 7, "27 آية", 77, 77 },
                    { 478, "سورة الحج", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4408), "الثانوية", 4, "صف 5", 8, "28 آية", 78, 78 },
                    { 479, "سورة المؤمنون", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4411), "الثانوية", 5, "صف 6", 9, "29 آية", 79, 79 },
                    { 480, "سورة النور", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4414), "الثانوية", 1, "صف 1", 10, "10 آية", 80, 80 },
                    { 481, "سورة الفرقان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4417), "الثانوية", 2, "صف 2", 1, "11 آية", 81, 81 },
                    { 482, "سورة الشعراء", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4420), "الثانوية", 3, "صف 3", 2, "12 آية", 82, 82 },
                    { 483, "سورة النمل", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4439), "الثانوية", 4, "صف 4", 3, "13 آية", 83, 83 },
                    { 484, "سورة القصص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4442), "الثانوية", 5, "صف 5", 4, "14 آية", 84, 84 },
                    { 485, "سورة العنكبوت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4446), "الثانوية", 1, "صف 6", 5, "15 آية", 85, 85 },
                    { 486, "سورة الروم", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4449), "الثانوية", 2, "صف 1", 6, "16 آية", 86, 86 },
                    { 487, "سورة لقمان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4452), "الثانوية", 3, "صف 2", 7, "17 آية", 87, 87 },
                    { 488, "سورة السجدة", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4455), "الثانوية", 4, "صف 3", 8, "18 آية", 88, 88 },
                    { 489, "سورة الأحزاب", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4458), "الثانوية", 5, "صف 4", 9, "19 آية", 89, 89 },
                    { 490, "سورة سبأ", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4461), "الثانوية", 1, "صف 5", 10, "20 آية", 90, 90 },
                    { 491, "سورة فاطر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4464), "الثانوية", 2, "صف 6", 1, "21 آية", 91, 91 },
                    { 492, "سورة يس", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4467), "الثانوية", 3, "صف 1", 2, "22 آية", 92, 92 },
                    { 493, "سورة الصافات", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4470), "الثانوية", 4, "صف 2", 3, "23 آية", 93, 93 },
                    { 494, "سورة ص", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4473), "الثانوية", 5, "صف 3", 4, "24 آية", 94, 94 },
                    { 495, "سورة الزمر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4476), "الثانوية", 1, "صف 4", 5, "25 آية", 95, 95 },
                    { 496, "سورة غافر", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4488), "الثانوية", 2, "صف 5", 6, "26 آية", 96, 96 },
                    { 497, "سورة فصلت", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4491), "الثانوية", 3, "صف 6", 7, "27 آية", 97, 97 },
                    { 498, "سورة الشورى", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4494), "الثانوية", 4, "صف 1", 8, "28 آية", 98, 98 },
                    { 499, "سورة الزخرف", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4509), "الثانوية", 5, "صف 2", 9, "29 آية", 99, 99 },
                    { 500, "سورة الدخان", new DateTime(2025, 11, 3, 5, 23, 23, 939, DateTimeKind.Local).AddTicks(4512), "الثانوية", 1, "صف 3", 10, "10 آية", 100, 100 }
                });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 11, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 11, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 10, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 10, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 4, new DateOnly(2025, 10, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 10, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 10, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 10, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 10, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 10, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 17) });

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
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 10, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 10, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 10, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 10, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 10, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26,
                column: "date",
                value: new DateOnly(2025, 10, 8));

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 10, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 10, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 10, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 10, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 10, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 10, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 10, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 10, new DateOnly(2025, 9, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 9, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 9, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 9, new DateOnly(2025, 9, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 9, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 5, new DateOnly(2025, 9, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 1, new DateOnly(2025, 9, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 9, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 6, new DateOnly(2025, 9, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 1, new DateOnly(2025, 9, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 9, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 1, new DateOnly(2025, 9, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 9, new DateOnly(2025, 9, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 9, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 5, new DateOnly(2025, 9, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 5, new DateOnly(2025, 9, 9) });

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
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 9, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 9, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 10, new DateOnly(2025, 9, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 9, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 8, new DateOnly(2025, 9, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 5, new DateOnly(2025, 9, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 9, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 8, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 7, new DateOnly(2025, 8, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 26) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 25) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 8, 24) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 23) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 22) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 21) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 3, new DateOnly(2025, 8, 20) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 19) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 3, new DateOnly(2025, 8, 18) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 17) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 7, new DateOnly(2025, 8, 16) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 8, 15) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 8, 14) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 8, new DateOnly(2025, 8, 13) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 9, new DateOnly(2025, 8, 12) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 6, new DateOnly(2025, 8, 11) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 1, 2, new DateOnly(2025, 8, 10) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 3, new DateOnly(2025, 8, 9) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 8, 8) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 8, 7) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 9, new DateOnly(2025, 8, 6) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 5) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 6, new DateOnly(2025, 8, 4) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 2, new DateOnly(2025, 8, 3) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93,
                columns: new[] { "AttendanceStatus", "date" },
                values: new object[] { 1, new DateOnly(2025, 8, 2) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 3, 8, new DateOnly(2025, 8, 1) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 2, new DateOnly(2025, 7, 31) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 2, new DateOnly(2025, 7, 30) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 7, 29) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 7, new DateOnly(2025, 7, 28) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99,
                columns: new[] { "HalaqaId", "date" },
                values: new object[] { 10, new DateOnly(2025, 7, 27) });

            migrationBuilder.UpdateData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100,
                columns: new[] { "AttendanceStatus", "HalaqaId", "date" },
                values: new object[] { 2, 10, new DateOnly(2025, 7, 26) });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 2), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 11, 1), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 31), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 30), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 29), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 28), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 27), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 26), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 25), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 24), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 23), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 22), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 21), 7, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 20), 4, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 19), 3, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 18), 10, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17,
                column: "Date",
                value: new DateOnly(2025, 10, 17));

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 16), 6, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 15), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 14), 7, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 13), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 12), 10 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 11), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 10), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 9), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 8), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 7), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 10, 6), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 5), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 4), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 3), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 2), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 10, 1), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 30), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 29), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 28), 10, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 27), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 26), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 25), 7, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 24), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 41,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 23), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 22), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 21), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 44,
                columns: new[] { "Date", "Status" },
                values: new object[] { new DateOnly(2025, 9, 20), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 19), 3, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 18), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 17), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 16), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 15), 3, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 14), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 13), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 12), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 11), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 10), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 9), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 8), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 7), 9, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 6), 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 5), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 4), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 3), 9, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 9, 2), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 9, 1), 6 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 31), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 30), 4, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 29), 5, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 28), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 27), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 26), 7 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 25), 2, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 24), 2, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 72,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 23), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 22), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 21), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 20), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 19), 1, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 18), 8 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 17), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 79,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 16), 5, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 15), 9, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 14), 2, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 13), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 12), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 11), 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 10), 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 9), 1, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 8), 5, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 7), 10, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 6), 4, 2 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 5), 6, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 4), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 92,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 3), 5 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 8, 2), 4 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 8, 1), 8, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 31), 8, 3 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96,
                columns: new[] { "Date", "RecordedBy" },
                values: new object[] { new DateOnly(2025, 7, 30), 9 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 29), 8, 3 });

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
                values: new object[] { new DateOnly(2025, 7, 27), 1, 1 });

            migrationBuilder.UpdateData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100,
                columns: new[] { "Date", "RecordedBy", "Status" },
                values: new object[] { new DateOnly(2025, 7, 26), 10, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_AppreciationAndGrades_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID");

            migrationBuilder.AddForeignKey(
                name: "FK_AppreciationAndGrades_GradesType_GradeTypeID",
                table: "AppreciationAndGrades",
                column: "GradeTypeID",
                principalTable: "GradesType",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
