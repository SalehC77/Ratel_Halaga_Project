using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ratel_Api.Migrations
{
    /// <inheritdoc />
    public partial class seeddata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DailyMemorization",
                columns: new[] { "Id", "Appreciation", "Date", "FromPage", "StudentGrade", "StudentID", "Surah", "ToPage" },
                values: new object[,]
                {
                    { 1, "جيد", new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 243, 79, 45, "التوبة", 246 },
                    { 2, "ممتاز", new DateTime(2025, 10, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 288, 72, 64, "الأنعام", 290 },
                    { 3, "جيد جدًا", new DateTime(2025, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 124, 77, 46, "آل عمران", 125 },
                    { 4, "جيد جدًا", new DateTime(2025, 10, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 306, 94, 72, "الأعراف", 308 },
                    { 5, "ممتاز", new DateTime(2025, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 340, 77, 86, "المائدة", 341 },
                    { 6, "مقبول", new DateTime(2025, 10, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 233, 84, 100, "الأعراف", 236 },
                    { 7, "جيد", new DateTime(2025, 10, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 495, 94, 66, "التوبة", 497 },
                    { 8, "مقبول", new DateTime(2025, 10, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 74, 34, "النساء", 4 },
                    { 9, "جيد", new DateTime(2025, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 242, 91, 66, "الأعراف", 244 },
                    { 10, "جيد جدًا", new DateTime(2025, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 299, 72, 99, "البقرة", 300 },
                    { 11, "جيد", new DateTime(2025, 10, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 17, 91, 76, "الأنفال", 19 },
                    { 12, "جيد", new DateTime(2025, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 338, 75, 87, "الأعراف", 339 },
                    { 13, "جيد", new DateTime(2025, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 81, 72, 22, "التوبة", 83 },
                    { 14, "جيد", new DateTime(2025, 10, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 463, 85, 48, "آل عمران", 465 },
                    { 15, "جيد جدًا", new DateTime(2025, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 98, 11, "البقرة", 37 },
                    { 16, "جيد جدًا", new DateTime(2025, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 485, 99, 58, "البقرة", 488 },
                    { 17, "جيد جدًا", new DateTime(2025, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 59, 94, 92, "الأعراف", 61 },
                    { 18, "مقبول", new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 212, 92, 30, "التوبة", 214 },
                    { 19, "جيد جدًا", new DateTime(2025, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 157, 81, 50, "التوبة", 160 },
                    { 20, "ممتاز", new DateTime(2025, 10, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 132, 78, 27, "الأنعام", 133 },
                    { 21, "مقبول", new DateTime(2025, 10, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 205, 91, 75, "آل عمران", 206 },
                    { 22, "ممتاز", new DateTime(2025, 10, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 450, 90, 35, "البقرة", 451 },
                    { 23, "مقبول", new DateTime(2025, 10, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 146, 75, 10, "الأنفال", 148 },
                    { 24, "مقبول", new DateTime(2025, 10, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 204, 80, 95, "الأعراف", 205 },
                    { 25, "جيد جدًا", new DateTime(2025, 10, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 363, 89, 19, "الأعراف", 365 },
                    { 26, "ممتاز", new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 406, 82, 63, "النساء", 409 },
                    { 27, "جيد", new DateTime(2025, 10, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 447, 94, 56, "الأنعام", 450 },
                    { 28, "ممتاز", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 71, 81, 7, "المائدة", 73 },
                    { 29, "جيد جدًا", new DateTime(2025, 10, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 162, 89, 85, "المائدة", 163 },
                    { 30, "جيد جدًا", new DateTime(2025, 10, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 103, 82, 30, "المائدة", 104 },
                    { 31, "جيد جدًا", new DateTime(2025, 10, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 312, 73, 46, "البقرة", 314 },
                    { 32, "ممتاز", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 125, 84, 48, "الأنفال", 127 },
                    { 33, "مقبول", new DateTime(2025, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 455, 75, 85, "الأنعام", 458 },
                    { 34, "جيد جدًا", new DateTime(2025, 9, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 486, 91, 27, "التوبة", 488 },
                    { 35, "جيد", new DateTime(2025, 9, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 19, 91, 50, "الأعراف", 20 },
                    { 36, "جيد", new DateTime(2025, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 94, 88, 75, "البقرة", 96 },
                    { 37, "مقبول", new DateTime(2025, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 323, 77, 78, "الأنعام", 325 },
                    { 38, "ممتاز", new DateTime(2025, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 318, 92, 66, "آل عمران", 321 },
                    { 39, "جيد", new DateTime(2025, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 351, 98, 46, "الأنفال", 354 },
                    { 40, "ممتاز", new DateTime(2025, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, 77, 12, "البقرة", 33 },
                    { 41, "جيد", new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 146, 76, 43, "النساء", 149 },
                    { 42, "مقبول", new DateTime(2025, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 474, 79, 80, "النساء", 476 },
                    { 43, "مقبول", new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 196, 84, 1, "النساء", 197 },
                    { 44, "ممتاز", new DateTime(2025, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 102, 75, 48, "آل عمران", 103 },
                    { 45, "ممتاز", new DateTime(2025, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 187, 91, 97, "الأعراف", 190 },
                    { 46, "مقبول", new DateTime(2025, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 183, 89, 60, "النساء", 186 },
                    { 47, "جيد جدًا", new DateTime(2025, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 96, 4, "البقرة", 35 },
                    { 48, "ممتاز", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 440, 99, 80, "آل عمران", 441 },
                    { 49, "جيد جدًا", new DateTime(2025, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, 89, 53, "آل عمران", 27 },
                    { 50, "ممتاز", new DateTime(2025, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 307, 88, 99, "المائدة", 310 },
                    { 51, "مقبول", new DateTime(2025, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 101, 96, 76, "النساء", 104 },
                    { 52, "مقبول", new DateTime(2025, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 276, 91, 3, "البقرة", 279 },
                    { 53, "ممتاز", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 411, 93, 63, "التوبة", 412 },
                    { 54, "جيد", new DateTime(2025, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 135, 90, 51, "الأنفال", 136 },
                    { 55, "ممتاز", new DateTime(2025, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 267, 78, 96, "البقرة", 269 },
                    { 56, "ممتاز", new DateTime(2025, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 306, 89, 9, "النساء", 307 },
                    { 57, "جيد جدًا", new DateTime(2025, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 491, 81, 3, "آل عمران", 494 },
                    { 58, "ممتاز", new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 498, 78, 28, "آل عمران", 500 },
                    { 59, "جيد جدًا", new DateTime(2025, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 188, 73, 47, "الأنعام", 190 },
                    { 60, "ممتاز", new DateTime(2025, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 426, 90, 65, "الأعراف", 427 },
                    { 61, "ممتاز", new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 415, 97, 79, "البقرة", 418 },
                    { 62, "ممتاز", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 428, 84, 31, "الأنعام", 430 },
                    { 63, "ممتاز", new DateTime(2025, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 164, 83, 73, "المائدة", 165 },
                    { 64, "جيد", new DateTime(2025, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 51, 73, 84, "التوبة", 53 },
                    { 65, "جيد", new DateTime(2025, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 279, 77, 64, "النساء", 281 },
                    { 66, "مقبول", new DateTime(2025, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 480, 72, 86, "البقرة", 481 },
                    { 67, "مقبول", new DateTime(2025, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 435, 85, 1, "آل عمران", 436 },
                    { 68, "جيد", new DateTime(2025, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 408, 82, 98, "التوبة", 409 },
                    { 69, "ممتاز", new DateTime(2025, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 40, 76, 5, "آل عمران", 41 },
                    { 70, "ممتاز", new DateTime(2025, 8, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 161, 70, 32, "البقرة", 162 },
                    { 71, "مقبول", new DateTime(2025, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 273, 89, 61, "الأنعام", 276 },
                    { 72, "جيد", new DateTime(2025, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 360, 87, 19, "البقرة", 361 },
                    { 73, "مقبول", new DateTime(2025, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 32, 90, 70, "الأنعام", 33 },
                    { 74, "ممتاز", new DateTime(2025, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 75, 20, "النساء", 15 },
                    { 75, "مقبول", new DateTime(2025, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 410, 72, 100, "آل عمران", 412 },
                    { 76, "مقبول", new DateTime(2025, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 228, 82, 73, "آل عمران", 230 },
                    { 77, "مقبول", new DateTime(2025, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 225, 88, 94, "التوبة", 227 },
                    { 78, "جيد", new DateTime(2025, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 471, 95, 20, "الأنفال", 473 },
                    { 79, "جيد جدًا", new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 97, 92, "الأعراف", 35 },
                    { 80, "مقبول", new DateTime(2025, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 415, 92, 19, "النساء", 418 },
                    { 81, "مقبول", new DateTime(2025, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 213, 72, 57, "المائدة", 215 },
                    { 82, "ممتاز", new DateTime(2025, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 196, 74, 51, "التوبة", 197 },
                    { 83, "ممتاز", new DateTime(2025, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 147, 78, 4, "آل عمران", 150 },
                    { 84, "مقبول", new DateTime(2025, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 352, 87, 30, "المائدة", 354 },
                    { 85, "جيد", new DateTime(2025, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 318, 100, 90, "الأعراف", 321 },
                    { 86, "ممتاز", new DateTime(2025, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 385, 89, 35, "الأنعام", 388 },
                    { 87, "جيد جدًا", new DateTime(2025, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 217, 76, 21, "الأنفال", 218 },
                    { 88, "مقبول", new DateTime(2025, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 221, 78, 98, "الأعراف", 224 },
                    { 89, "جيد جدًا", new DateTime(2025, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 73, 84, 60, "المائدة", 75 },
                    { 90, "جيد جدًا", new DateTime(2025, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 299, 99, 66, "الأنفال", 302 },
                    { 91, "مقبول", new DateTime(2025, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 432, 73, 33, "التوبة", 435 },
                    { 92, "مقبول", new DateTime(2025, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 390, 97, 28, "التوبة", 392 },
                    { 93, "ممتاز", new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 384, 86, 80, "الأنفال", 387 },
                    { 94, "جيد جدًا", new DateTime(2025, 7, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 93, 95, 53, "النساء", 95 },
                    { 95, "مقبول", new DateTime(2025, 7, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 169, 86, 67, "البقرة", 170 },
                    { 96, "ممتاز", new DateTime(2025, 7, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 367, 94, 47, "البقرة", 370 },
                    { 97, "جيد", new DateTime(2025, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 425, 72, 1, "التوبة", 427 },
                    { 98, "جيد", new DateTime(2025, 7, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 61, 76, 53, "الأعراف", 64 },
                    { 99, "جيد جدًا", new DateTime(2025, 7, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 380, 83, 13, "النساء", 382 },
                    { 100, "ممتاز", new DateTime(2025, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 349, 100, 15, "التوبة", 352 },
                    { 101, "ممتاز", new DateTime(2025, 7, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 291, 96, 38, "الأعراف", 293 },
                    { 102, "جيد", new DateTime(2025, 7, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 364, 76, 96, "النساء", 365 },
                    { 103, "جيد جدًا", new DateTime(2025, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 24, 96, 43, "المائدة", 26 },
                    { 104, "جيد جدًا", new DateTime(2025, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 416, 83, 71, "الأعراف", 418 },
                    { 105, "ممتاز", new DateTime(2025, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 220, 92, 10, "البقرة", 221 },
                    { 106, "جيد", new DateTime(2025, 7, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 385, 81, 85, "النساء", 387 },
                    { 107, "جيد", new DateTime(2025, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 97, 99, 44, "التوبة", 100 },
                    { 108, "مقبول", new DateTime(2025, 7, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 345, 100, 5, "الأنعام", 346 },
                    { 109, "مقبول", new DateTime(2025, 7, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 195, 75, 93, "التوبة", 197 },
                    { 110, "جيد جدًا", new DateTime(2025, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 245, 86, 55, "الأعراف", 246 },
                    { 111, "ممتاز", new DateTime(2025, 7, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 11, 75, 82, "الأعراف", 13 },
                    { 112, "جيد جدًا", new DateTime(2025, 7, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 439, 96, 66, "المائدة", 442 },
                    { 113, "ممتاز", new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 183, 78, 75, "التوبة", 185 },
                    { 114, "جيد جدًا", new DateTime(2025, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 451, 100, 92, "البقرة", 454 },
                    { 115, "جيد جدًا", new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 191, 90, 44, "التوبة", 194 },
                    { 116, "جيد جدًا", new DateTime(2025, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 371, 81, 94, "الأنعام", 372 },
                    { 117, "جيد", new DateTime(2025, 7, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 413, 86, 2, "النساء", 414 },
                    { 118, "جيد جدًا", new DateTime(2025, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 197, 77, 68, "آل عمران", 200 },
                    { 119, "ممتاز", new DateTime(2025, 7, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 154, 99, 18, "التوبة", 157 },
                    { 120, "ممتاز", new DateTime(2025, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 483, 95, 70, "المائدة", 486 },
                    { 121, "جيد", new DateTime(2025, 7, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 184, 70, 54, "الأنفال", 185 },
                    { 122, "جيد", new DateTime(2025, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 237, 93, 27, "البقرة", 239 },
                    { 123, "جيد", new DateTime(2025, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 347, 80, 31, "الأنعام", 349 },
                    { 124, "مقبول", new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 34, 95, 68, "آل عمران", 36 },
                    { 125, "مقبول", new DateTime(2025, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 46, 89, 96, "التوبة", 49 },
                    { 126, "مقبول", new DateTime(2025, 6, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 360, 94, 64, "النساء", 363 },
                    { 127, "مقبول", new DateTime(2025, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 459, 82, 95, "الأنفال", 460 },
                    { 128, "مقبول", new DateTime(2025, 6, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 434, 96, 5, "الأعراف", 436 },
                    { 129, "جيد جدًا", new DateTime(2025, 6, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 456, 94, 23, "الأنعام", 457 },
                    { 130, "جيد", new DateTime(2025, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 223, 86, 36, "المائدة", 226 },
                    { 131, "مقبول", new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 130, 71, 100, "آل عمران", 132 },
                    { 132, "مقبول", new DateTime(2025, 6, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 472, 94, 12, "الأنفال", 475 },
                    { 133, "جيد", new DateTime(2025, 6, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 207, 84, 16, "الأنعام", 209 },
                    { 134, "جيد", new DateTime(2025, 6, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 360, 75, 14, "التوبة", 363 },
                    { 135, "جيد", new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 79, 56, "الأنعام", 38 },
                    { 136, "مقبول", new DateTime(2025, 6, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 82, 84, "الأنفال", 38 },
                    { 137, "جيد جدًا", new DateTime(2025, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 263, 90, 67, "الأنعام", 264 },
                    { 138, "جيد", new DateTime(2025, 6, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 239, 83, 15, "الأنعام", 242 },
                    { 139, "ممتاز", new DateTime(2025, 6, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 370, 73, 67, "التوبة", 372 },
                    { 140, "جيد", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 88, 50, "آل عمران", 38 },
                    { 141, "جيد", new DateTime(2025, 6, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 26, 89, 83, "النساء", 27 },
                    { 142, "ممتاز", new DateTime(2025, 6, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 184, 92, 41, "البقرة", 187 },
                    { 143, "مقبول", new DateTime(2025, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 374, 100, 84, "الأنعام", 376 },
                    { 144, "ممتاز", new DateTime(2025, 6, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 180, 71, 64, "الأعراف", 181 },
                    { 145, "مقبول", new DateTime(2025, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 316, 88, 12, "المائدة", 317 },
                    { 146, "ممتاز", new DateTime(2025, 6, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 147, 99, 80, "التوبة", 150 },
                    { 147, "جيد جدًا", new DateTime(2025, 6, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 14, 82, 33, "الأنفال", 17 },
                    { 148, "مقبول", new DateTime(2025, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 459, 70, 92, "النساء", 461 },
                    { 149, "مقبول", new DateTime(2025, 6, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 351, 73, 66, "البقرة", 354 },
                    { 150, "جيد", new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 45, 94, 30, "التوبة", 46 },
                    { 151, "جيد جدًا", new DateTime(2025, 6, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 451, 83, 89, "البقرة", 453 },
                    { 152, "ممتاز", new DateTime(2025, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 435, 96, 15, "النساء", 438 },
                    { 153, "مقبول", new DateTime(2025, 6, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 464, 81, 88, "التوبة", 466 },
                    { 154, "جيد جدًا", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 154, 95, 95, "التوبة", 157 },
                    { 155, "مقبول", new DateTime(2025, 5, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 33, 74, 26, "الأعراف", 35 },
                    { 156, "جيد جدًا", new DateTime(2025, 5, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 110, 85, 56, "الأنفال", 112 },
                    { 157, "ممتاز", new DateTime(2025, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 335, 80, 34, "البقرة", 336 },
                    { 158, "ممتاز", new DateTime(2025, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 173, 91, 37, "النساء", 174 },
                    { 159, "جيد", new DateTime(2025, 5, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, 88, 24, "آل عمران", 8 },
                    { 160, "مقبول", new DateTime(2025, 5, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 156, 95, 28, "التوبة", 159 },
                    { 161, "جيد جدًا", new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 422, 71, 80, "النساء", 424 },
                    { 162, "ممتاز", new DateTime(2025, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 208, 90, 23, "آل عمران", 211 },
                    { 163, "جيد جدًا", new DateTime(2025, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 208, 95, 42, "المائدة", 209 },
                    { 164, "جيد", new DateTime(2025, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 38, 77, 88, "الأنفال", 39 },
                    { 165, "جيد", new DateTime(2025, 5, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 79, 79, 40, "البقرة", 80 },
                    { 166, "جيد جدًا", new DateTime(2025, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 262, 98, 44, "التوبة", 263 },
                    { 167, "جيد", new DateTime(2025, 5, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 359, 86, 48, "البقرة", 361 },
                    { 168, "مقبول", new DateTime(2025, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 281, 91, 38, "الأنعام", 282 },
                    { 169, "ممتاز", new DateTime(2025, 5, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 302, 95, 77, "الأنفال", 304 },
                    { 170, "ممتاز", new DateTime(2025, 5, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 211, 75, 45, "الأنعام", 213 },
                    { 171, "جيد", new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 204, 86, 22, "آل عمران", 206 },
                    { 172, "مقبول", new DateTime(2025, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 233, 73, 3, "المائدة", 236 },
                    { 173, "جيد جدًا", new DateTime(2025, 5, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 197, 71, 48, "الأنعام", 199 },
                    { 174, "جيد", new DateTime(2025, 5, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 37, 76, 35, "الأنعام", 38 },
                    { 175, "جيد جدًا", new DateTime(2025, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 84, 90, "النساء", 8 },
                    { 176, "جيد", new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 430, 90, 22, "البقرة", 432 },
                    { 177, "جيد جدًا", new DateTime(2025, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 493, 92, 93, "التوبة", 494 },
                    { 178, "جيد جدًا", new DateTime(2025, 5, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 303, 88, 86, "النساء", 305 },
                    { 179, "مقبول", new DateTime(2025, 5, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 268, 97, 48, "المائدة", 270 },
                    { 180, "ممتاز", new DateTime(2025, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 244, 93, 48, "المائدة", 247 },
                    { 181, "جيد جدًا", new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 428, 87, 21, "آل عمران", 429 },
                    { 182, "جيد", new DateTime(2025, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 176, 70, 2, "البقرة", 178 },
                    { 183, "مقبول", new DateTime(2025, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 21, 92, 8, "البقرة", 24 },
                    { 184, "جيد جدًا", new DateTime(2025, 5, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 224, 100, 44, "الأنفال", 226 },
                    { 185, "جيد جدًا", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 431, 87, 73, "النساء", 432 },
                    { 186, "ممتاز", new DateTime(2025, 4, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 225, 100, 97, "المائدة", 226 },
                    { 187, "جيد جدًا", new DateTime(2025, 4, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 46, 73, 53, "الأنعام", 48 },
                    { 188, "جيد", new DateTime(2025, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 36, 86, 14, "البقرة", 37 },
                    { 189, "ممتاز", new DateTime(2025, 4, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 136, 100, 61, "آل عمران", 138 },
                    { 190, "مقبول", new DateTime(2025, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 484, 86, 43, "الأعراف", 487 },
                    { 191, "ممتاز", new DateTime(2025, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 69, 74, 30, "التوبة", 72 },
                    { 192, "ممتاز", new DateTime(2025, 4, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 291, 90, 11, "التوبة", 293 },
                    { 193, "مقبول", new DateTime(2025, 4, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 418, 73, 33, "النساء", 421 },
                    { 194, "مقبول", new DateTime(2025, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 23, 88, 16, "المائدة", 26 },
                    { 195, "جيد جدًا", new DateTime(2025, 4, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), 294, 79, 8, "النساء", 296 },
                    { 196, "جيد جدًا", new DateTime(2025, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 347, 100, 60, "الأنفال", 349 },
                    { 197, "ممتاز", new DateTime(2025, 4, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, 89, 18, "البقرة", 16 },
                    { 198, "جيد", new DateTime(2025, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 270, 90, 66, "المائدة", 273 },
                    { 199, "ممتاز", new DateTime(2025, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 99, 95, 86, "التوبة", 101 },
                    { 200, "مقبول", new DateTime(2025, 4, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 129, 94, 5, "المائدة", 132 }
                });

            migrationBuilder.InsertData(
                table: "DailyReview",
                columns: new[] { "Id", "Appreciation", "Date", "FromNumber", "StudentGrade", "StudentID", "Surah", "ToNumber" },
                values: new object[,]
                {
                    { 1, "ممتاز", new DateOnly(2025, 11, 1), 198, 72, 6, "الأنفال", 199 },
                    { 2, "جيد", new DateOnly(2025, 10, 31), 63, 85, 95, "النساء", 64 },
                    { 3, "جيد جدًا", new DateOnly(2025, 10, 30), 133, 80, 87, "النساء", 137 },
                    { 4, "جيد", new DateOnly(2025, 10, 29), 13, 86, 42, "الفاتحة", 17 },
                    { 5, "ممتاز", new DateOnly(2025, 10, 28), 91, 98, 2, "آل عمران", 93 },
                    { 6, "ممتاز", new DateOnly(2025, 10, 27), 121, 89, 40, "المائدة", 122 },
                    { 7, "مقبول", new DateOnly(2025, 10, 26), 135, 100, 6, "البقرة", 139 },
                    { 8, "مقبول", new DateOnly(2025, 10, 25), 152, 83, 28, "التوبة", 156 },
                    { 9, "ممتاز", new DateOnly(2025, 10, 24), 73, 82, 62, "الأنعام", 77 },
                    { 10, "جيد", new DateOnly(2025, 10, 23), 100, 74, 50, "الأنفال", 105 },
                    { 11, "مقبول", new DateOnly(2025, 10, 22), 185, 82, 38, "الأعراف", 187 },
                    { 12, "مقبول", new DateOnly(2025, 10, 21), 4, 98, 78, "التوبة", 6 },
                    { 13, "جيد جدًا", new DateOnly(2025, 10, 20), 98, 77, 6, "البقرة", 101 },
                    { 14, "ممتاز", new DateOnly(2025, 10, 19), 113, 89, 37, "الفاتحة", 115 },
                    { 15, "ممتاز", new DateOnly(2025, 10, 18), 1, 98, 57, "التوبة", 4 },
                    { 16, "جيد جدًا", new DateOnly(2025, 10, 17), 186, 91, 62, "النساء", 188 },
                    { 17, "ممتاز", new DateOnly(2025, 10, 16), 137, 87, 60, "المائدة", 140 },
                    { 18, "جيد جدًا", new DateOnly(2025, 10, 15), 185, 86, 25, "النساء", 189 },
                    { 19, "جيد", new DateOnly(2025, 10, 14), 21, 90, 49, "النساء", 23 },
                    { 20, "جيد", new DateOnly(2025, 10, 13), 127, 89, 64, "الأنفال", 131 },
                    { 21, "ممتاز", new DateOnly(2025, 10, 12), 142, 86, 20, "التوبة", 143 },
                    { 22, "جيد", new DateOnly(2025, 10, 11), 8, 73, 85, "المائدة", 11 },
                    { 23, "مقبول", new DateOnly(2025, 10, 10), 12, 75, 43, "الأعراف", 16 },
                    { 24, "جيد جدًا", new DateOnly(2025, 10, 9), 190, 82, 75, "البقرة", 191 },
                    { 25, "مقبول", new DateOnly(2025, 10, 8), 158, 88, 74, "الأنعام", 160 },
                    { 26, "جيد", new DateOnly(2025, 10, 7), 1, 70, 56, "الأنفال", 4 },
                    { 27, "جيد", new DateOnly(2025, 10, 6), 59, 93, 21, "التوبة", 62 },
                    { 28, "ممتاز", new DateOnly(2025, 10, 5), 53, 87, 7, "الفاتحة", 54 },
                    { 29, "ممتاز", new DateOnly(2025, 10, 4), 55, 77, 76, "الأنعام", 58 },
                    { 30, "جيد جدًا", new DateOnly(2025, 10, 3), 74, 80, 35, "الأعراف", 75 },
                    { 31, "ممتاز", new DateOnly(2025, 10, 2), 151, 88, 94, "التوبة", 155 },
                    { 32, "ممتاز", new DateOnly(2025, 10, 1), 170, 73, 33, "الأنفال", 174 },
                    { 33, "مقبول", new DateOnly(2025, 9, 30), 57, 93, 82, "المائدة", 58 },
                    { 34, "جيد", new DateOnly(2025, 9, 29), 81, 81, 96, "المائدة", 85 },
                    { 35, "جيد", new DateOnly(2025, 9, 28), 95, 81, 90, "النساء", 99 },
                    { 36, "جيد", new DateOnly(2025, 9, 27), 45, 96, 70, "آل عمران", 46 },
                    { 37, "مقبول", new DateOnly(2025, 9, 26), 98, 97, 26, "الأنعام", 100 },
                    { 38, "جيد", new DateOnly(2025, 9, 25), 195, 70, 62, "المائدة", 200 },
                    { 39, "جيد", new DateOnly(2025, 9, 24), 153, 73, 12, "التوبة", 158 },
                    { 40, "مقبول", new DateOnly(2025, 9, 23), 150, 86, 78, "البقرة", 151 },
                    { 41, "جيد جدًا", new DateOnly(2025, 9, 22), 131, 78, 87, "آل عمران", 133 },
                    { 42, "جيد جدًا", new DateOnly(2025, 9, 21), 124, 93, 36, "الأنعام", 128 },
                    { 43, "ممتاز", new DateOnly(2025, 9, 20), 175, 100, 21, "المائدة", 178 },
                    { 44, "مقبول", new DateOnly(2025, 9, 19), 4, 79, 23, "آل عمران", 6 },
                    { 45, "ممتاز", new DateOnly(2025, 9, 18), 3, 96, 100, "البقرة", 8 },
                    { 46, "جيد جدًا", new DateOnly(2025, 9, 17), 150, 71, 54, "الفاتحة", 151 },
                    { 47, "جيد جدًا", new DateOnly(2025, 9, 16), 153, 86, 85, "المائدة", 158 },
                    { 48, "مقبول", new DateOnly(2025, 9, 15), 116, 75, 29, "آل عمران", 119 },
                    { 49, "جيد جدًا", new DateOnly(2025, 9, 14), 120, 94, 53, "الفاتحة", 121 },
                    { 50, "مقبول", new DateOnly(2025, 9, 13), 13, 87, 81, "الأعراف", 16 },
                    { 51, "جيد جدًا", new DateOnly(2025, 9, 12), 37, 75, 40, "الأعراف", 41 },
                    { 52, "جيد", new DateOnly(2025, 9, 11), 114, 77, 90, "الأنعام", 115 },
                    { 53, "مقبول", new DateOnly(2025, 9, 10), 38, 74, 73, "الأعراف", 39 },
                    { 54, "جيد", new DateOnly(2025, 9, 9), 76, 88, 70, "النساء", 79 },
                    { 55, "مقبول", new DateOnly(2025, 9, 8), 80, 84, 75, "الأعراف", 82 },
                    { 56, "مقبول", new DateOnly(2025, 9, 7), 24, 91, 79, "الفاتحة", 27 },
                    { 57, "جيد", new DateOnly(2025, 9, 6), 67, 91, 83, "آل عمران", 69 },
                    { 58, "مقبول", new DateOnly(2025, 9, 5), 91, 99, 77, "آل عمران", 92 },
                    { 59, "جيد جدًا", new DateOnly(2025, 9, 4), 149, 81, 27, "التوبة", 154 },
                    { 60, "ممتاز", new DateOnly(2025, 9, 3), 110, 95, 25, "الأنعام", 114 },
                    { 61, "ممتاز", new DateOnly(2025, 9, 2), 69, 71, 100, "آل عمران", 70 },
                    { 62, "مقبول", new DateOnly(2025, 9, 1), 33, 89, 7, "آل عمران", 38 },
                    { 63, "ممتاز", new DateOnly(2025, 8, 31), 197, 72, 34, "آل عمران", 201 },
                    { 64, "جيد", new DateOnly(2025, 8, 30), 64, 89, 72, "الأنعام", 65 },
                    { 65, "جيد", new DateOnly(2025, 8, 29), 164, 95, 44, "البقرة", 168 },
                    { 66, "ممتاز", new DateOnly(2025, 8, 28), 4, 94, 5, "الأعراف", 8 },
                    { 67, "ممتاز", new DateOnly(2025, 8, 27), 2, 92, 25, "النساء", 3 },
                    { 68, "جيد", new DateOnly(2025, 8, 26), 186, 77, 73, "الأعراف", 188 },
                    { 69, "جيد جدًا", new DateOnly(2025, 8, 25), 177, 72, 75, "الأنعام", 181 },
                    { 70, "جيد جدًا", new DateOnly(2025, 8, 24), 32, 78, 80, "آل عمران", 33 },
                    { 71, "ممتاز", new DateOnly(2025, 8, 23), 75, 89, 1, "الفاتحة", 79 },
                    { 72, "جيد", new DateOnly(2025, 8, 22), 84, 89, 62, "الأعراف", 88 },
                    { 73, "مقبول", new DateOnly(2025, 8, 21), 45, 98, 9, "الفاتحة", 47 },
                    { 74, "جيد", new DateOnly(2025, 8, 20), 22, 87, 66, "المائدة", 24 },
                    { 75, "جيد", new DateOnly(2025, 8, 19), 175, 70, 59, "النساء", 178 },
                    { 76, "جيد جدًا", new DateOnly(2025, 8, 18), 184, 90, 44, "التوبة", 187 },
                    { 77, "ممتاز", new DateOnly(2025, 8, 17), 1, 79, 83, "التوبة", 2 },
                    { 78, "مقبول", new DateOnly(2025, 8, 16), 21, 83, 71, "النساء", 26 },
                    { 79, "ممتاز", new DateOnly(2025, 8, 15), 46, 90, 44, "المائدة", 51 },
                    { 80, "جيد جدًا", new DateOnly(2025, 8, 14), 14, 83, 14, "المائدة", 19 },
                    { 81, "جيد جدًا", new DateOnly(2025, 8, 13), 120, 76, 43, "المائدة", 124 },
                    { 82, "جيد جدًا", new DateOnly(2025, 8, 12), 10, 72, 37, "آل عمران", 14 },
                    { 83, "جيد", new DateOnly(2025, 8, 11), 164, 89, 66, "البقرة", 167 },
                    { 84, "ممتاز", new DateOnly(2025, 8, 10), 189, 87, 96, "الفاتحة", 190 },
                    { 85, "مقبول", new DateOnly(2025, 8, 9), 103, 92, 77, "الأنعام", 108 },
                    { 86, "جيد جدًا", new DateOnly(2025, 8, 8), 196, 85, 12, "النساء", 197 },
                    { 87, "مقبول", new DateOnly(2025, 8, 7), 116, 94, 52, "التوبة", 120 },
                    { 88, "مقبول", new DateOnly(2025, 8, 6), 107, 96, 16, "الأنعام", 108 },
                    { 89, "جيد", new DateOnly(2025, 8, 5), 171, 79, 52, "الفاتحة", 172 },
                    { 90, "جيد جدًا", new DateOnly(2025, 8, 4), 170, 77, 56, "الأنفال", 173 },
                    { 91, "مقبول", new DateOnly(2025, 8, 3), 78, 91, 16, "البقرة", 81 },
                    { 92, "جيد جدًا", new DateOnly(2025, 8, 2), 25, 81, 33, "البقرة", 29 },
                    { 93, "جيد جدًا", new DateOnly(2025, 8, 1), 113, 70, 23, "الفاتحة", 117 },
                    { 94, "جيد جدًا", new DateOnly(2025, 7, 31), 115, 77, 85, "المائدة", 117 },
                    { 95, "جيد", new DateOnly(2025, 7, 30), 14, 92, 42, "آل عمران", 17 },
                    { 96, "ممتاز", new DateOnly(2025, 7, 29), 31, 75, 71, "الأنفال", 36 },
                    { 97, "ممتاز", new DateOnly(2025, 7, 28), 158, 84, 84, "البقرة", 161 },
                    { 98, "جيد", new DateOnly(2025, 7, 27), 67, 95, 34, "آل عمران", 69 },
                    { 99, "جيد", new DateOnly(2025, 7, 26), 166, 84, 15, "الفاتحة", 167 },
                    { 100, "مقبول", new DateOnly(2025, 7, 25), 113, 86, 57, "التوبة", 117 },
                    { 101, "ممتاز", new DateOnly(2025, 7, 24), 167, 80, 71, "التوبة", 172 },
                    { 102, "مقبول", new DateOnly(2025, 7, 23), 87, 90, 7, "الأعراف", 91 },
                    { 103, "جيد", new DateOnly(2025, 7, 22), 73, 80, 24, "الأنفال", 75 },
                    { 104, "مقبول", new DateOnly(2025, 7, 21), 68, 81, 61, "الأنعام", 72 },
                    { 105, "ممتاز", new DateOnly(2025, 7, 20), 39, 71, 97, "البقرة", 41 },
                    { 106, "جيد جدًا", new DateOnly(2025, 7, 19), 177, 70, 3, "المائدة", 179 },
                    { 107, "مقبول", new DateOnly(2025, 7, 18), 198, 77, 68, "الأعراف", 200 },
                    { 108, "جيد جدًا", new DateOnly(2025, 7, 17), 73, 91, 93, "البقرة", 74 },
                    { 109, "جيد", new DateOnly(2025, 7, 16), 1, 83, 58, "الأنعام", 4 },
                    { 110, "جيد", new DateOnly(2025, 7, 15), 30, 79, 60, "الفاتحة", 32 },
                    { 111, "جيد جدًا", new DateOnly(2025, 7, 14), 71, 89, 20, "الأنفال", 72 },
                    { 112, "جيد جدًا", new DateOnly(2025, 7, 13), 5, 78, 2, "آل عمران", 10 },
                    { 113, "جيد جدًا", new DateOnly(2025, 7, 12), 58, 94, 3, "الأنعام", 63 },
                    { 114, "جيد", new DateOnly(2025, 7, 11), 103, 95, 81, "الفاتحة", 104 },
                    { 115, "جيد جدًا", new DateOnly(2025, 7, 10), 170, 78, 77, "المائدة", 173 },
                    { 116, "مقبول", new DateOnly(2025, 7, 9), 111, 73, 5, "الأنعام", 112 },
                    { 117, "جيد جدًا", new DateOnly(2025, 7, 8), 17, 84, 54, "الأنفال", 21 },
                    { 118, "جيد", new DateOnly(2025, 7, 7), 191, 85, 36, "النساء", 195 },
                    { 119, "مقبول", new DateOnly(2025, 7, 6), 55, 91, 78, "الأعراف", 56 },
                    { 120, "ممتاز", new DateOnly(2025, 7, 5), 54, 90, 74, "الفاتحة", 55 },
                    { 121, "جيد جدًا", new DateOnly(2025, 7, 4), 92, 89, 8, "الأعراف", 94 },
                    { 122, "جيد جدًا", new DateOnly(2025, 7, 3), 175, 89, 71, "الأنفال", 177 },
                    { 123, "جيد", new DateOnly(2025, 7, 2), 116, 85, 90, "الأنعام", 120 },
                    { 124, "جيد", new DateOnly(2025, 7, 1), 86, 80, 25, "المائدة", 89 },
                    { 125, "جيد", new DateOnly(2025, 6, 30), 184, 76, 31, "البقرة", 189 },
                    { 126, "جيد جدًا", new DateOnly(2025, 6, 29), 113, 80, 1, "آل عمران", 117 },
                    { 127, "ممتاز", new DateOnly(2025, 6, 28), 171, 77, 10, "التوبة", 173 },
                    { 128, "مقبول", new DateOnly(2025, 6, 27), 185, 93, 36, "الأنفال", 186 },
                    { 129, "جيد جدًا", new DateOnly(2025, 6, 26), 29, 71, 87, "الأعراف", 32 },
                    { 130, "جيد جدًا", new DateOnly(2025, 6, 25), 183, 80, 30, "الأعراف", 184 },
                    { 131, "جيد", new DateOnly(2025, 6, 24), 81, 99, 11, "المائدة", 84 },
                    { 132, "جيد", new DateOnly(2025, 6, 23), 14, 85, 40, "النساء", 15 },
                    { 133, "مقبول", new DateOnly(2025, 6, 22), 119, 98, 40, "الأنعام", 124 },
                    { 134, "مقبول", new DateOnly(2025, 6, 21), 165, 100, 93, "الأعراف", 166 },
                    { 135, "جيد جدًا", new DateOnly(2025, 6, 20), 12, 89, 92, "الأنعام", 16 },
                    { 136, "جيد", new DateOnly(2025, 6, 19), 189, 70, 87, "الفاتحة", 192 },
                    { 137, "مقبول", new DateOnly(2025, 6, 18), 91, 91, 98, "الأنعام", 95 },
                    { 138, "مقبول", new DateOnly(2025, 6, 17), 189, 83, 74, "النساء", 191 },
                    { 139, "جيد", new DateOnly(2025, 6, 16), 102, 82, 7, "الأعراف", 104 },
                    { 140, "ممتاز", new DateOnly(2025, 6, 15), 124, 78, 25, "آل عمران", 128 },
                    { 141, "جيد", new DateOnly(2025, 6, 14), 106, 98, 93, "البقرة", 108 },
                    { 142, "مقبول", new DateOnly(2025, 6, 13), 51, 98, 8, "آل عمران", 55 },
                    { 143, "مقبول", new DateOnly(2025, 6, 12), 151, 85, 20, "آل عمران", 155 },
                    { 144, "مقبول", new DateOnly(2025, 6, 11), 94, 100, 27, "النساء", 98 },
                    { 145, "جيد", new DateOnly(2025, 6, 10), 166, 100, 93, "المائدة", 168 },
                    { 146, "جيد جدًا", new DateOnly(2025, 6, 9), 38, 88, 80, "الأنعام", 41 },
                    { 147, "ممتاز", new DateOnly(2025, 6, 8), 160, 85, 5, "التوبة", 165 },
                    { 148, "ممتاز", new DateOnly(2025, 6, 7), 177, 80, 53, "النساء", 179 },
                    { 149, "مقبول", new DateOnly(2025, 6, 6), 115, 78, 29, "التوبة", 118 },
                    { 150, "مقبول", new DateOnly(2025, 6, 5), 179, 78, 94, "الفاتحة", 181 },
                    { 151, "جيد جدًا", new DateOnly(2025, 6, 4), 116, 75, 27, "الأعراف", 120 },
                    { 152, "ممتاز", new DateOnly(2025, 6, 3), 41, 85, 72, "النساء", 46 },
                    { 153, "جيد جدًا", new DateOnly(2025, 6, 2), 109, 85, 23, "البقرة", 112 },
                    { 154, "ممتاز", new DateOnly(2025, 6, 1), 97, 73, 91, "المائدة", 101 },
                    { 155, "مقبول", new DateOnly(2025, 5, 31), 85, 97, 19, "الأنعام", 90 },
                    { 156, "جيد", new DateOnly(2025, 5, 30), 72, 100, 72, "الفاتحة", 76 },
                    { 157, "جيد", new DateOnly(2025, 5, 29), 86, 84, 73, "الفاتحة", 88 },
                    { 158, "جيد", new DateOnly(2025, 5, 28), 93, 89, 26, "الأنفال", 97 },
                    { 159, "ممتاز", new DateOnly(2025, 5, 27), 79, 98, 56, "المائدة", 81 },
                    { 160, "جيد جدًا", new DateOnly(2025, 5, 26), 62, 85, 48, "الأعراف", 66 },
                    { 161, "مقبول", new DateOnly(2025, 5, 25), 75, 88, 21, "النساء", 80 },
                    { 162, "مقبول", new DateOnly(2025, 5, 24), 134, 77, 8, "الأنفال", 139 },
                    { 163, "جيد", new DateOnly(2025, 5, 23), 180, 97, 83, "الأنعام", 183 },
                    { 164, "ممتاز", new DateOnly(2025, 5, 22), 179, 89, 94, "التوبة", 180 },
                    { 165, "جيد جدًا", new DateOnly(2025, 5, 21), 26, 75, 56, "البقرة", 31 },
                    { 166, "ممتاز", new DateOnly(2025, 5, 20), 145, 85, 99, "الفاتحة", 148 },
                    { 167, "جيد جدًا", new DateOnly(2025, 5, 19), 145, 76, 95, "آل عمران", 146 },
                    { 168, "جيد جدًا", new DateOnly(2025, 5, 18), 48, 73, 26, "البقرة", 50 },
                    { 169, "ممتاز", new DateOnly(2025, 5, 17), 104, 79, 96, "آل عمران", 108 },
                    { 170, "جيد", new DateOnly(2025, 5, 16), 28, 72, 99, "المائدة", 30 },
                    { 171, "جيد جدًا", new DateOnly(2025, 5, 15), 23, 88, 24, "النساء", 26 },
                    { 172, "جيد", new DateOnly(2025, 5, 14), 72, 83, 35, "الفاتحة", 73 },
                    { 173, "ممتاز", new DateOnly(2025, 5, 13), 1, 90, 26, "آل عمران", 6 },
                    { 174, "مقبول", new DateOnly(2025, 5, 12), 196, 87, 48, "الفاتحة", 201 },
                    { 175, "ممتاز", new DateOnly(2025, 5, 11), 62, 86, 25, "الأنعام", 65 },
                    { 176, "جيد", new DateOnly(2025, 5, 10), 127, 74, 27, "المائدة", 132 },
                    { 177, "مقبول", new DateOnly(2025, 5, 9), 66, 87, 90, "النساء", 69 },
                    { 178, "مقبول", new DateOnly(2025, 5, 8), 103, 86, 15, "الأنعام", 104 },
                    { 179, "جيد", new DateOnly(2025, 5, 7), 175, 91, 40, "البقرة", 180 },
                    { 180, "جيد جدًا", new DateOnly(2025, 5, 6), 190, 93, 28, "آل عمران", 194 },
                    { 181, "مقبول", new DateOnly(2025, 5, 5), 160, 89, 78, "النساء", 162 },
                    { 182, "مقبول", new DateOnly(2025, 5, 4), 123, 75, 20, "الأنعام", 125 },
                    { 183, "مقبول", new DateOnly(2025, 5, 3), 150, 96, 99, "الفاتحة", 155 },
                    { 184, "مقبول", new DateOnly(2025, 5, 2), 63, 96, 78, "آل عمران", 68 },
                    { 185, "جيد", new DateOnly(2025, 5, 1), 88, 97, 65, "الأعراف", 92 },
                    { 186, "مقبول", new DateOnly(2025, 4, 30), 69, 100, 1, "البقرة", 73 },
                    { 187, "مقبول", new DateOnly(2025, 4, 29), 48, 96, 39, "الفاتحة", 51 },
                    { 188, "جيد جدًا", new DateOnly(2025, 4, 28), 169, 84, 88, "المائدة", 170 },
                    { 189, "جيد", new DateOnly(2025, 4, 27), 159, 86, 98, "آل عمران", 160 },
                    { 190, "مقبول", new DateOnly(2025, 4, 26), 140, 77, 17, "البقرة", 145 },
                    { 191, "ممتاز", new DateOnly(2025, 4, 25), 53, 82, 8, "البقرة", 55 },
                    { 192, "ممتاز", new DateOnly(2025, 4, 24), 76, 71, 18, "آل عمران", 81 },
                    { 193, "ممتاز", new DateOnly(2025, 4, 23), 147, 96, 37, "آل عمران", 150 },
                    { 194, "ممتاز", new DateOnly(2025, 4, 22), 4, 83, 100, "المائدة", 9 },
                    { 195, "جيد جدًا", new DateOnly(2025, 4, 21), 167, 84, 72, "المائدة", 172 },
                    { 196, "جيد", new DateOnly(2025, 4, 20), 181, 94, 96, "المائدة", 182 },
                    { 197, "مقبول", new DateOnly(2025, 4, 19), 80, 87, 60, "الأنعام", 83 },
                    { 198, "جيد جدًا", new DateOnly(2025, 4, 18), 156, 70, 45, "آل عمران", 158 },
                    { 199, "ممتاز", new DateOnly(2025, 4, 17), 199, 97, 10, "المائدة", 200 },
                    { 200, "جيد جدًا", new DateOnly(2025, 4, 16), 157, 81, 23, "المائدة", 161 }
                });

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(2994));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3005));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3088));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3122));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3149));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3179));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3207));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3212));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3217));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3315));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3319));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3329));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3334));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3344));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3349));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3395));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3409));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3414));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3419));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3439));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3471));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3525));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3539));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3573));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3602));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3608));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3636));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3642));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3757));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3787));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3793));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3860));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3875));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3927));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3971));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(3987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4003));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4017));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4024));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4037));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4044));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4051));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4143));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4179));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4220));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4225));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4292));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4326));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4369));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4379));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4393));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4398));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4403));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4408));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4415));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4447));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4453));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4487));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4502));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4560));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4570));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4575));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4580));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4585));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4590));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4640));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4673));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4693));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4740));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4745));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4755));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4764));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4769));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4784));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4789));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4799));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4827));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4832));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4841));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4864));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4874));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4879));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4911));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4917));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4926));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4943));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(4996));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5023));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5028));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5033));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5043));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5048));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5101));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5106));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5124));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5129));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5149));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5163));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5205));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5214));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5224));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5229));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5234));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5239));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5281));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5286));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5291));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5311));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5342));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5352));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5357));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5367));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5372));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5419));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5424));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5438));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5443));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5453));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5458));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5463));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5468));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5495));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5516));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5526));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5531));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5535));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5540));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5545));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5550));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5555));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5618));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5633));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5646));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5674));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5679));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5683));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5693));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5698));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5725));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5758));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5763));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5768));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5773));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5788));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5792));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5807));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5811));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5848));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5853));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5858));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5863));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5890));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5945));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5958));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5968));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5973));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5978));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5988));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(5993));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6045));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6050));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6055));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6065));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6070));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6113));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6120));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6125));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6130));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6140));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6145));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6155));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6159));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6196));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6201));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6210));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6223));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6228));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6233));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6239));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6243));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6253));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6288));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6312));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6317));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6327));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6331));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6426));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6462));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6467));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6472));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6477));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6482));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6498));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6503));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6508));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6522));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6571));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6576));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6594));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6599));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6604));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6609));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6614));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6627));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6632));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6672));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6677));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6699));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6708));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6713));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6718));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6731));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6736));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6780));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6785));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6790));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6795));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6800));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6805));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6824));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6834));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6839));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6867));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6872));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6896));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6901));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6905));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6931));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6936));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6941));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6986));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(6995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7025));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7040));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7068));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7073));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7078));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7082));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7092));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7097));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7102));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7107));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7112));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7146));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7151));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7156));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7166));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7185));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7227));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7237));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7247));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7257));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7262));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7266));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7276));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7300));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 37, 46, 392, DateTimeKind.Local).AddTicks(7327));

            migrationBuilder.InsertData(
                table: "StudentAttendance",
                columns: new[] { "StudentAttendanceId", "AttendanceStatus", "HalaqaId", "StudentId", "date" },
                values: new object[,]
                {
                    { 1, 3, 1, 1, new DateOnly(2025, 11, 1) },
                    { 2, 1, 7, 2, new DateOnly(2025, 10, 31) },
                    { 3, 3, 6, 3, new DateOnly(2025, 10, 30) },
                    { 4, 1, 7, 4, new DateOnly(2025, 10, 29) },
                    { 5, 1, 2, 5, new DateOnly(2025, 10, 28) },
                    { 6, 3, 10, 6, new DateOnly(2025, 10, 27) },
                    { 7, 1, 10, 7, new DateOnly(2025, 10, 26) },
                    { 8, 1, 6, 8, new DateOnly(2025, 10, 25) },
                    { 9, 1, 7, 9, new DateOnly(2025, 10, 24) },
                    { 10, 3, 8, 10, new DateOnly(2025, 10, 23) },
                    { 11, 3, 8, 11, new DateOnly(2025, 10, 22) },
                    { 12, 1, 2, 12, new DateOnly(2025, 10, 21) },
                    { 13, 2, 1, 13, new DateOnly(2025, 10, 20) },
                    { 14, 3, 8, 14, new DateOnly(2025, 10, 19) },
                    { 15, 2, 10, 15, new DateOnly(2025, 10, 18) },
                    { 16, 2, 10, 16, new DateOnly(2025, 10, 17) },
                    { 17, 3, 9, 17, new DateOnly(2025, 10, 16) },
                    { 18, 2, 9, 18, new DateOnly(2025, 10, 15) },
                    { 19, 3, 2, 19, new DateOnly(2025, 10, 14) },
                    { 20, 2, 3, 20, new DateOnly(2025, 10, 13) },
                    { 21, 2, 8, 21, new DateOnly(2025, 10, 12) },
                    { 22, 2, 7, 22, new DateOnly(2025, 10, 11) },
                    { 23, 2, 6, 23, new DateOnly(2025, 10, 10) },
                    { 24, 1, 10, 24, new DateOnly(2025, 10, 9) },
                    { 25, 1, 7, 25, new DateOnly(2025, 10, 8) },
                    { 26, 3, 5, 26, new DateOnly(2025, 10, 7) },
                    { 27, 1, 8, 27, new DateOnly(2025, 10, 6) },
                    { 28, 3, 10, 28, new DateOnly(2025, 10, 5) },
                    { 29, 3, 3, 29, new DateOnly(2025, 10, 4) },
                    { 30, 1, 4, 30, new DateOnly(2025, 10, 3) },
                    { 31, 3, 1, 31, new DateOnly(2025, 10, 2) },
                    { 32, 1, 6, 32, new DateOnly(2025, 10, 1) },
                    { 33, 3, 5, 33, new DateOnly(2025, 9, 30) },
                    { 34, 1, 8, 34, new DateOnly(2025, 9, 29) },
                    { 35, 1, 10, 35, new DateOnly(2025, 9, 28) },
                    { 36, 1, 2, 36, new DateOnly(2025, 9, 27) },
                    { 37, 2, 4, 37, new DateOnly(2025, 9, 26) },
                    { 38, 2, 6, 38, new DateOnly(2025, 9, 25) },
                    { 39, 1, 9, 39, new DateOnly(2025, 9, 24) },
                    { 40, 2, 8, 40, new DateOnly(2025, 9, 23) },
                    { 41, 1, 4, 41, new DateOnly(2025, 9, 22) },
                    { 42, 3, 7, 42, new DateOnly(2025, 9, 21) },
                    { 43, 2, 4, 43, new DateOnly(2025, 9, 20) },
                    { 44, 2, 10, 44, new DateOnly(2025, 9, 19) },
                    { 45, 1, 4, 45, new DateOnly(2025, 9, 18) },
                    { 46, 2, 1, 46, new DateOnly(2025, 9, 17) },
                    { 47, 3, 4, 47, new DateOnly(2025, 9, 16) },
                    { 48, 3, 8, 48, new DateOnly(2025, 9, 15) },
                    { 49, 2, 9, 49, new DateOnly(2025, 9, 14) },
                    { 50, 3, 4, 50, new DateOnly(2025, 9, 13) },
                    { 51, 1, 3, 51, new DateOnly(2025, 9, 12) },
                    { 52, 1, 7, 52, new DateOnly(2025, 9, 11) },
                    { 53, 3, 10, 53, new DateOnly(2025, 9, 10) },
                    { 54, 1, 5, 54, new DateOnly(2025, 9, 9) },
                    { 55, 2, 10, 55, new DateOnly(2025, 9, 8) },
                    { 56, 1, 6, 56, new DateOnly(2025, 9, 7) },
                    { 57, 2, 6, 57, new DateOnly(2025, 9, 6) },
                    { 58, 3, 7, 58, new DateOnly(2025, 9, 5) },
                    { 59, 2, 7, 59, new DateOnly(2025, 9, 4) },
                    { 60, 2, 4, 60, new DateOnly(2025, 9, 3) },
                    { 61, 2, 4, 61, new DateOnly(2025, 9, 2) },
                    { 62, 2, 6, 62, new DateOnly(2025, 9, 1) },
                    { 63, 3, 5, 63, new DateOnly(2025, 8, 31) },
                    { 64, 2, 10, 64, new DateOnly(2025, 8, 30) },
                    { 65, 3, 7, 65, new DateOnly(2025, 8, 29) },
                    { 66, 2, 5, 66, new DateOnly(2025, 8, 28) },
                    { 67, 3, 9, 67, new DateOnly(2025, 8, 27) },
                    { 68, 3, 5, 68, new DateOnly(2025, 8, 26) },
                    { 69, 1, 1, 69, new DateOnly(2025, 8, 25) },
                    { 70, 1, 2, 70, new DateOnly(2025, 8, 24) },
                    { 71, 1, 6, 71, new DateOnly(2025, 8, 23) },
                    { 72, 1, 1, 72, new DateOnly(2025, 8, 22) },
                    { 73, 2, 4, 73, new DateOnly(2025, 8, 21) },
                    { 74, 3, 8, 74, new DateOnly(2025, 8, 20) },
                    { 75, 3, 9, 75, new DateOnly(2025, 8, 19) },
                    { 76, 3, 3, 76, new DateOnly(2025, 8, 18) },
                    { 77, 2, 2, 77, new DateOnly(2025, 8, 17) },
                    { 78, 2, 7, 78, new DateOnly(2025, 8, 16) },
                    { 79, 3, 9, 79, new DateOnly(2025, 8, 15) },
                    { 80, 3, 7, 80, new DateOnly(2025, 8, 14) },
                    { 81, 2, 10, 81, new DateOnly(2025, 8, 13) },
                    { 82, 1, 4, 82, new DateOnly(2025, 8, 12) },
                    { 83, 3, 7, 83, new DateOnly(2025, 8, 11) },
                    { 84, 2, 9, 84, new DateOnly(2025, 8, 10) },
                    { 85, 2, 7, 85, new DateOnly(2025, 8, 9) },
                    { 86, 3, 7, 86, new DateOnly(2025, 8, 8) },
                    { 87, 3, 7, 87, new DateOnly(2025, 8, 7) },
                    { 88, 2, 3, 88, new DateOnly(2025, 8, 6) },
                    { 89, 3, 1, 89, new DateOnly(2025, 8, 5) },
                    { 90, 1, 2, 90, new DateOnly(2025, 8, 4) },
                    { 91, 2, 7, 91, new DateOnly(2025, 8, 3) },
                    { 92, 1, 9, 92, new DateOnly(2025, 8, 2) },
                    { 93, 1, 2, 93, new DateOnly(2025, 8, 1) },
                    { 94, 2, 6, 94, new DateOnly(2025, 7, 31) },
                    { 95, 1, 8, 95, new DateOnly(2025, 7, 30) },
                    { 96, 3, 2, 96, new DateOnly(2025, 7, 29) },
                    { 97, 3, 9, 97, new DateOnly(2025, 7, 28) },
                    { 98, 3, 8, 98, new DateOnly(2025, 7, 27) },
                    { 99, 1, 3, 99, new DateOnly(2025, 7, 26) },
                    { 100, 3, 7, 100, new DateOnly(2025, 7, 25) }
                });

            migrationBuilder.InsertData(
                table: "TeacherAttendance",
                columns: new[] { "TeacherAttendanceID", "Date", "RecordedBy", "Status", "TeacherID" },
                values: new object[,]
                {
                    { 1, new DateOnly(2025, 11, 1), 3, 3, 1 },
                    { 2, new DateOnly(2025, 10, 31), 7, 3, 2 },
                    { 3, new DateOnly(2025, 10, 30), 9, 1, 3 },
                    { 4, new DateOnly(2025, 10, 29), 4, 2, 4 },
                    { 5, new DateOnly(2025, 10, 28), 6, 1, 5 },
                    { 6, new DateOnly(2025, 10, 27), 1, 2, 6 },
                    { 7, new DateOnly(2025, 10, 26), 9, 1, 7 },
                    { 8, new DateOnly(2025, 10, 25), 2, 2, 8 },
                    { 9, new DateOnly(2025, 10, 24), 3, 2, 9 },
                    { 10, new DateOnly(2025, 10, 23), 1, 2, 10 },
                    { 11, new DateOnly(2025, 10, 22), 3, 3, 11 },
                    { 12, new DateOnly(2025, 10, 21), 6, 2, 12 },
                    { 13, new DateOnly(2025, 10, 20), 3, 2, 13 },
                    { 14, new DateOnly(2025, 10, 19), 5, 1, 14 },
                    { 15, new DateOnly(2025, 10, 18), 9, 2, 15 },
                    { 16, new DateOnly(2025, 10, 17), 3, 2, 16 },
                    { 17, new DateOnly(2025, 10, 16), 2, 3, 17 },
                    { 18, new DateOnly(2025, 10, 15), 7, 1, 18 },
                    { 19, new DateOnly(2025, 10, 14), 6, 3, 19 },
                    { 20, new DateOnly(2025, 10, 13), 5, 1, 20 },
                    { 21, new DateOnly(2025, 10, 12), 8, 1, 21 },
                    { 22, new DateOnly(2025, 10, 11), 9, 1, 22 },
                    { 23, new DateOnly(2025, 10, 10), 6, 1, 23 },
                    { 24, new DateOnly(2025, 10, 9), 1, 1, 24 },
                    { 25, new DateOnly(2025, 10, 8), 2, 3, 25 },
                    { 26, new DateOnly(2025, 10, 7), 3, 3, 26 },
                    { 27, new DateOnly(2025, 10, 6), 8, 3, 27 },
                    { 28, new DateOnly(2025, 10, 5), 7, 1, 28 },
                    { 29, new DateOnly(2025, 10, 4), 10, 1, 29 },
                    { 30, new DateOnly(2025, 10, 3), 9, 1, 30 },
                    { 31, new DateOnly(2025, 10, 2), 1, 3, 31 },
                    { 32, new DateOnly(2025, 10, 1), 5, 1, 32 },
                    { 33, new DateOnly(2025, 9, 30), 3, 2, 33 },
                    { 34, new DateOnly(2025, 9, 29), 8, 1, 34 },
                    { 35, new DateOnly(2025, 9, 28), 6, 1, 35 },
                    { 36, new DateOnly(2025, 9, 27), 6, 2, 36 },
                    { 37, new DateOnly(2025, 9, 26), 5, 3, 37 },
                    { 38, new DateOnly(2025, 9, 25), 3, 1, 38 },
                    { 39, new DateOnly(2025, 9, 24), 3, 3, 39 },
                    { 40, new DateOnly(2025, 9, 23), 2, 3, 40 },
                    { 41, new DateOnly(2025, 9, 22), 9, 1, 41 },
                    { 42, new DateOnly(2025, 9, 21), 3, 2, 42 },
                    { 43, new DateOnly(2025, 9, 20), 9, 2, 43 },
                    { 44, new DateOnly(2025, 9, 19), 6, 1, 44 },
                    { 45, new DateOnly(2025, 9, 18), 9, 1, 45 },
                    { 46, new DateOnly(2025, 9, 17), 2, 2, 46 },
                    { 47, new DateOnly(2025, 9, 16), 6, 3, 47 },
                    { 48, new DateOnly(2025, 9, 15), 8, 2, 48 },
                    { 49, new DateOnly(2025, 9, 14), 7, 2, 49 },
                    { 50, new DateOnly(2025, 9, 13), 10, 3, 50 },
                    { 51, new DateOnly(2025, 9, 12), 2, 2, 51 },
                    { 52, new DateOnly(2025, 9, 11), 7, 2, 52 },
                    { 53, new DateOnly(2025, 9, 10), 4, 1, 53 },
                    { 54, new DateOnly(2025, 9, 9), 8, 1, 54 },
                    { 55, new DateOnly(2025, 9, 8), 4, 1, 55 },
                    { 56, new DateOnly(2025, 9, 7), 3, 1, 56 },
                    { 57, new DateOnly(2025, 9, 6), 7, 1, 57 },
                    { 58, new DateOnly(2025, 9, 5), 9, 3, 58 },
                    { 59, new DateOnly(2025, 9, 4), 9, 2, 59 },
                    { 60, new DateOnly(2025, 9, 3), 3, 1, 60 },
                    { 61, new DateOnly(2025, 9, 2), 4, 3, 61 },
                    { 62, new DateOnly(2025, 9, 1), 1, 2, 62 },
                    { 63, new DateOnly(2025, 8, 31), 5, 1, 63 },
                    { 64, new DateOnly(2025, 8, 30), 6, 3, 64 },
                    { 65, new DateOnly(2025, 8, 29), 5, 1, 65 },
                    { 66, new DateOnly(2025, 8, 28), 2, 3, 66 },
                    { 67, new DateOnly(2025, 8, 27), 4, 2, 67 },
                    { 68, new DateOnly(2025, 8, 26), 7, 1, 68 },
                    { 69, new DateOnly(2025, 8, 25), 10, 1, 69 },
                    { 70, new DateOnly(2025, 8, 24), 5, 3, 70 },
                    { 71, new DateOnly(2025, 8, 23), 3, 2, 71 },
                    { 72, new DateOnly(2025, 8, 22), 4, 2, 72 },
                    { 73, new DateOnly(2025, 8, 21), 5, 2, 73 },
                    { 74, new DateOnly(2025, 8, 20), 9, 2, 74 },
                    { 75, new DateOnly(2025, 8, 19), 3, 3, 75 },
                    { 76, new DateOnly(2025, 8, 18), 5, 2, 76 },
                    { 77, new DateOnly(2025, 8, 17), 2, 2, 77 },
                    { 78, new DateOnly(2025, 8, 16), 7, 1, 78 },
                    { 79, new DateOnly(2025, 8, 15), 8, 3, 79 },
                    { 80, new DateOnly(2025, 8, 14), 5, 2, 80 },
                    { 81, new DateOnly(2025, 8, 13), 7, 1, 81 },
                    { 82, new DateOnly(2025, 8, 12), 9, 3, 82 },
                    { 83, new DateOnly(2025, 8, 11), 8, 2, 83 },
                    { 84, new DateOnly(2025, 8, 10), 1, 3, 84 },
                    { 85, new DateOnly(2025, 8, 9), 10, 1, 85 },
                    { 86, new DateOnly(2025, 8, 8), 9, 3, 86 },
                    { 87, new DateOnly(2025, 8, 7), 9, 1, 87 },
                    { 88, new DateOnly(2025, 8, 6), 7, 1, 88 },
                    { 89, new DateOnly(2025, 8, 5), 9, 3, 89 },
                    { 90, new DateOnly(2025, 8, 4), 8, 1, 90 },
                    { 91, new DateOnly(2025, 8, 3), 10, 2, 91 },
                    { 92, new DateOnly(2025, 8, 2), 7, 3, 92 },
                    { 93, new DateOnly(2025, 8, 1), 10, 2, 93 },
                    { 94, new DateOnly(2025, 7, 31), 2, 2, 94 },
                    { 95, new DateOnly(2025, 7, 30), 9, 2, 95 },
                    { 96, new DateOnly(2025, 7, 29), 3, 3, 96 },
                    { 97, new DateOnly(2025, 7, 28), 6, 1, 97 },
                    { 98, new DateOnly(2025, 7, 27), 4, 2, 98 },
                    { 99, new DateOnly(2025, 7, 26), 6, 2, 99 },
                    { 100, new DateOnly(2025, 7, 25), 5, 1, 100 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "DailyMemorization",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 183);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 184);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 185);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 186);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 187);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 188);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 189);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 190);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 191);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 192);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 193);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 194);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 195);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 196);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 197);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 198);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 199);

            migrationBuilder.DeleteData(
                table: "DailyReview",
                keyColumn: "Id",
                keyValue: 200);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "StudentAttendance",
                keyColumn: "StudentAttendanceId",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "TeacherAttendance",
                keyColumn: "TeacherAttendanceID",
                keyValue: 100);

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 672, DateTimeKind.Local).AddTicks(6288));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(333));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(371));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(426));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(433));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(437));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(441));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(445));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(449));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(454));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(465));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(469));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(494));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(499));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(503));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(506));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(510));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(514));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(519));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(522));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(527));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(530));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(582));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(587));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(600));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(603));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(607));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(611));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(615));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(625));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(629));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 38,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 39,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 40,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 41,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(663));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 42,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(667));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 43,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(670));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 44,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(674));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 45,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(678));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 46,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 47,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(685));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 48,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(689));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 49,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 50,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(715));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 51,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(719));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 52,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(723));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 53,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(727));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 54,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(730));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 55,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(734));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 56,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(738));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 57,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(742));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 58,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(746));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 59,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(749));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 60,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(779));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 61,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(783));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 62,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(787));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 63,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(791));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 64,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(794));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 65,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(798));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 66,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(802));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 67,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(806));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 68,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(809));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 69,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(813));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 70,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 71,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(838));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 72,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(842));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 73,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(846));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 74,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(850));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 75,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(857));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 76,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(861));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 77,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(865));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 78,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(869));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 79,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(872));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 80,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(884));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 81,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(888));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 82,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 83,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 84,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(918));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 85,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(921));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 86,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(925));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 87,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(929));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 88,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(935));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 89,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(939));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 90,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(943));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 91,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(947));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 92,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(950));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 93,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(972));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 94,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(976));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 95,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 96,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(983));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 97,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(987));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 98,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(991));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 99,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(995));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 100,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(998));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 101,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1002));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 102,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1006));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 103,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1013));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 104,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1035));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 105,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1039));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 106,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1044));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 107,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1048));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 108,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1052));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 109,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1056));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 110,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 111,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 112,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1067));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 113,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1071));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 114,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 115,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1100));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 116,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1104));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 117,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1108));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 118,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1112));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 119,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1116));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 120,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1119));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 121,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1123));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 122,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1127));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 123,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1131));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 124,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1134));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 125,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1138));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 126,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1161));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 127,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1164));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 128,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1168));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 129,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1172));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 130,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1176));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 131,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1180));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 132,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1183));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 133,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1187));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 134,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1199));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 135,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1202));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 136,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1206));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 137,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1228));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 138,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1232));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 139,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1236));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 140,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1239));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 141,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1248));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 142,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1252));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 143,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1256));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 144,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1259));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 145,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1263));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 146,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1267));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 147,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 148,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 149,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 150,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 151,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 152,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 153,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 154,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1317));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 155,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1321));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 156,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1328));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 157,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1332));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 158,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1335));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 159,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1339));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 160,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1361));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 161,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1365));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 162,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1369));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 163,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1373));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 164,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1377));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 165,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1381));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 166,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1385));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 167,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1389));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 168,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1392));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 169,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1405));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 170,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1409));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 171,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1431));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 172,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1434));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 173,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1438));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 174,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1442));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 175,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1446));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 176,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1450));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 177,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1453));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 178,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1457));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 179,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1461));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 180,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1465));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 181,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1468));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 182,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1492));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 183,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1496));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 184,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1500));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 185,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1504));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 186,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1507));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 187,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1511));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 188,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1522));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 189,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1526));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 190,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1530));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 191,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1534));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 192,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1538));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 193,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1562));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 194,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1566));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 195,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1569));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 196,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1573));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 197,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1577));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 198,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 199,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1584));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 200,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1588));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 201,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1592));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 202,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 203,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1600));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 204,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 205,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 206,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 207,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 208,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1640));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 209,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1644));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 210,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1647));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 211,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1651));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 212,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1655));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 213,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1659));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 214,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1662));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 215,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1684));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 216,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1688));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 217,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1692));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 218,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1696));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 219,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1700));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 220,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1703));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 221,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1707));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 222,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1711));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 223,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1717));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 224,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1721));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 225,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1725));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 226,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1747));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 227,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1750));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 228,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1754));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 229,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1758));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 230,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1762));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 231,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1766));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 232,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 233,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 234,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 235,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 236,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1786));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 237,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1808));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 238,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1812));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 239,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1816));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 240,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1819));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 241,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1823));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 242,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 243,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 244,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1843));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 245,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 246,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 247,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1855));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 248,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1882));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 249,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1886));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 250,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1890));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 251,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1894));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 252,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1898));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 253,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 254,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1906));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 255,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 256,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 257,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1918));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 258,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1922));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 259,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1925));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 260,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1953));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 261,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1957));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 262,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1961));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 263,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1965));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 264,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1969));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 265,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1973));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 266,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 267,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 268,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1985));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 269,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1989));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 270,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(1993));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 271,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 272,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 273,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2023));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 274,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 275,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 276,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 277,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2041));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 278,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2046));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 279,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2050));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 280,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2053));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 281,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2057));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 282,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2079));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 283,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 284,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 285,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2091));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 286,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2096));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 287,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2100));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 288,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2103));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 289,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2109));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 290,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2113));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 291,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2117));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 292,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2121));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 293,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2144));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 294,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2148));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 295,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2152));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 296,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2163));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 297,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2166));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 298,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2170));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 299,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2174));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 300,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2178));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 301,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2182));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 302,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2188));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 303,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2193));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 304,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 305,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 306,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 307,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2226));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 308,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2230));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 309,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2234));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 310,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2238));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 311,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2242));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 312,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2246));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 313,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2249));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 314,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2253));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 315,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 316,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2279));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 317,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2283));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 318,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2287));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 319,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 320,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 321,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2298));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 322,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2302));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 323,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2306));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 324,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2310));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 325,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2314));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 326,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2343));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 327,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2347));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 328,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2351));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 329,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2355));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 330,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2359));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 331,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2362));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 332,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2366));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 333,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2370));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 334,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2374));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 335,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2378));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 336,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2381));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 337,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2403));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 338,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2407));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 339,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2421));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 340,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2425));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 341,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2429));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 342,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2433));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 343,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2436));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 344,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2440));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 345,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2444));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 346,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2448));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 347,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2452));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 348,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2474));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 349,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2478));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 350,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2493));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 351,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2497));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 352,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2506));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 353,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2509));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 354,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2513));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 355,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2517));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 356,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2521));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 357,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2524));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 358,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2528));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 359,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2532));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 360,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2554));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 361,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2558));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 362,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2561));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 363,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2565));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 364,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2569));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 365,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2578));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 366,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2581));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 367,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2585));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 368,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2589));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 369,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2593));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 370,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2596));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 371,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2619));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 372,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2622));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 373,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2626));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 374,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2630));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 375,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2634));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 376,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2638));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 377,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2641));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 378,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2645));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 379,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2649));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 380,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2656));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 381,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2660));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 382,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2682));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 383,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2686));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 384,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2690));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 385,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2694));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 386,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2697));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 387,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2701));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 388,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2705));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 389,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2709));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 390,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2712));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 391,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2716));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 392,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 393,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2744));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 394,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2748));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 395,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2751));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 396,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2755));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 397,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2759));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 398,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2763));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 399,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2767));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 400,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2770));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 401,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2774));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 402,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2778));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 403,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2782));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 404,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2813));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 405,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2817));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 406,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2821));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 407,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2825));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 408,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2829));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 409,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2832));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 410,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2836));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 411,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2840));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 412,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2844));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 413,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2847));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 414,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2851));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 415,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2873));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 416,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2877));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 417,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2881));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 418,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2885));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 419,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2891));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 420,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2895));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 421,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2899));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 422,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2903));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 423,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2906));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 424,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 425,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2914));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 426,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2937));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 427,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2940));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 428,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2944));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 429,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2948));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 430,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2952));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 431,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2956));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 432,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2959));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 433,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2963));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 434,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2970));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 435,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2973));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 436,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(2977));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 437,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3000));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 438,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3003));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 439,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3008));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 440,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3012));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 441,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3015));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 442,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3019));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 443,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3023));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 444,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3027));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 445,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 446,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3034));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 447,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3038));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 448,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3060));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 449,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3064));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 450,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3068));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 451,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3072));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 452,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3075));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 453,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3079));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 454,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3083));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 455,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3087));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 456,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3090));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 457,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3094));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 458,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3105));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 459,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3128));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 460,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3131));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 461,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3135));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 462,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3139));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 463,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3143));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 464,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3147));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 465,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3150));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 466,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3154));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 467,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3158));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 468,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3162));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 469,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3165));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 470,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3169));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 471,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3191));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 472,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3195));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 473,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3203));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 474,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3207));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 475,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3211));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 476,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3215));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 477,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3219));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 478,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3222));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 479,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3226));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 480,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3230));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 481,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3234));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 482,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3256));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 483,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3260));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 484,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3263));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 485,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3267));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 486,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3271));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 487,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3275));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 488,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3282));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 489,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3286));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 490,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3290));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 491,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3294));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 492,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3297));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 493,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3301));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 494,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3305));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 495,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3309));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 496,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3313));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 497,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3316));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 498,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3320));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 499,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3324));

            migrationBuilder.UpdateData(
                table: "Student",
                keyColumn: "StudentID",
                keyValue: 500,
                column: "CreatedAt",
                value: new DateTime(2025, 11, 2, 8, 27, 4, 676, DateTimeKind.Local).AddTicks(3328));
        }
    }
}
