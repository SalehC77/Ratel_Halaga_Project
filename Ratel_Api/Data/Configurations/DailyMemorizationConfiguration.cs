using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Configurations
{
    public class DailyMemorizationConfiguration : IEntityTypeConfiguration<DailyMemorization>
    {
        public void Configure(EntityTypeBuilder<DailyMemorization> builder)
        {
            builder.HasData(
                new DailyMemorization
                {
                    Id = 1,
                    StudentID = 45,
                    Date = new DateTime(2025, 11, 1),
                    Surah = "التوبة",
                    FromPage = 243,
                    ToPage = 246,
                    StudentGrade = 79,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 2,
                    StudentID = 64,
                    Date = new DateTime(2025, 10, 31),
                    Surah = "الأنعام",
                    FromPage = 288,
                    ToPage = 290,
                    StudentGrade = 72,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 3,
                    StudentID = 46,
                    Date = new DateTime(2025, 10, 30),
                    Surah = "آل عمران",
                    FromPage = 124,
                    ToPage = 125,
                    StudentGrade = 77,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 4,
                    StudentID = 72,
                    Date = new DateTime(2025, 10, 29),
                    Surah = "الأعراف",
                    FromPage = 306,
                    ToPage = 308,
                    StudentGrade = 94,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 5,
                    StudentID = 86,
                    Date = new DateTime(2025, 10, 28),
                    Surah = "المائدة",
                    FromPage = 340,
                    ToPage = 341,
                    StudentGrade = 77,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 6,
                    StudentID = 100,
                    Date = new DateTime(2025, 10, 27),
                    Surah = "الأعراف",
                    FromPage = 233,
                    ToPage = 236,
                    StudentGrade = 84,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 7,
                    StudentID = 66,
                    Date = new DateTime(2025, 10, 26),
                    Surah = "التوبة",
                    FromPage = 495,
                    ToPage = 497,
                    StudentGrade = 94,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 8,
                    StudentID = 34,
                    Date = new DateTime(2025, 10, 25),
                    Surah = "النساء",
                    FromPage = 3,
                    ToPage = 4,
                    StudentGrade = 74,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 9,
                    StudentID = 66,
                    Date = new DateTime(2025, 10, 24),
                    Surah = "الأعراف",
                    FromPage = 242,
                    ToPage = 244,
                    StudentGrade = 91,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 10,
                    StudentID = 99,
                    Date = new DateTime(2025, 10, 23),
                    Surah = "البقرة",
                    FromPage = 299,
                    ToPage = 300,
                    StudentGrade = 72,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 11,
                    StudentID = 76,
                    Date = new DateTime(2025, 10, 22),
                    Surah = "الأنفال",
                    FromPage = 17,
                    ToPage = 19,
                    StudentGrade = 91,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 12,
                    StudentID = 87,
                    Date = new DateTime(2025, 10, 21),
                    Surah = "الأعراف",
                    FromPage = 338,
                    ToPage = 339,
                    StudentGrade = 75,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 13,
                    StudentID = 22,
                    Date = new DateTime(2025, 10, 20),
                    Surah = "التوبة",
                    FromPage = 81,
                    ToPage = 83,
                    StudentGrade = 72,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 14,
                    StudentID = 48,
                    Date = new DateTime(2025, 10, 19),
                    Surah = "آل عمران",
                    FromPage = 463,
                    ToPage = 465,
                    StudentGrade = 85,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 15,
                    StudentID = 11,
                    Date = new DateTime(2025, 10, 18),
                    Surah = "البقرة",
                    FromPage = 34,
                    ToPage = 37,
                    StudentGrade = 98,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 16,
                    StudentID = 58,
                    Date = new DateTime(2025, 10, 17),
                    Surah = "البقرة",
                    FromPage = 485,
                    ToPage = 488,
                    StudentGrade = 99,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 17,
                    StudentID = 92,
                    Date = new DateTime(2025, 10, 16),
                    Surah = "الأعراف",
                    FromPage = 59,
                    ToPage = 61,
                    StudentGrade = 94,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 18,
                    StudentID = 30,
                    Date = new DateTime(2025, 10, 15),
                    Surah = "التوبة",
                    FromPage = 212,
                    ToPage = 214,
                    StudentGrade = 92,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 19,
                    StudentID = 50,
                    Date = new DateTime(2025, 10, 14),
                    Surah = "التوبة",
                    FromPage = 157,
                    ToPage = 160,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 20,
                    StudentID = 27,
                    Date = new DateTime(2025, 10, 13),
                    Surah = "الأنعام",
                    FromPage = 132,
                    ToPage = 133,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 21,
                    StudentID = 75,
                    Date = new DateTime(2025, 10, 12),
                    Surah = "آل عمران",
                    FromPage = 205,
                    ToPage = 206,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 22,
                    StudentID = 35,
                    Date = new DateTime(2025, 10, 11),
                    Surah = "البقرة",
                    FromPage = 450,
                    ToPage = 451,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 23,
                    StudentID = 10,
                    Date = new DateTime(2025, 10, 10),
                    Surah = "الأنفال",
                    FromPage = 146,
                    ToPage = 148,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 24,
                    StudentID = 95,
                    Date = new DateTime(2025, 10, 9),
                    Surah = "الأعراف",
                    FromPage = 204,
                    ToPage = 205,
                    StudentGrade = 80,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 25,
                    StudentID = 19,
                    Date = new DateTime(2025, 10, 8),
                    Surah = "الأعراف",
                    FromPage = 363,
                    ToPage = 365,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 26,
                    StudentID = 63,
                    Date = new DateTime(2025, 10, 7),
                    Surah = "النساء",
                    FromPage = 406,
                    ToPage = 409,
                    StudentGrade = 82,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 27,
                    StudentID = 56,
                    Date = new DateTime(2025, 10, 6),
                    Surah = "الأنعام",
                    FromPage = 447,
                    ToPage = 450,
                    StudentGrade = 94,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 28,
                    StudentID = 7,
                    Date = new DateTime(2025, 10, 5),
                    Surah = "المائدة",
                    FromPage = 71,
                    ToPage = 73,
                    StudentGrade = 81,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 29,
                    StudentID = 85,
                    Date = new DateTime(2025, 10, 4),
                    Surah = "المائدة",
                    FromPage = 162,
                    ToPage = 163,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 30,
                    StudentID = 30,
                    Date = new DateTime(2025, 10, 3),
                    Surah = "المائدة",
                    FromPage = 103,
                    ToPage = 104,
                    StudentGrade = 82,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 31,
                    StudentID = 46,
                    Date = new DateTime(2025, 10, 2),
                    Surah = "البقرة",
                    FromPage = 312,
                    ToPage = 314,
                    StudentGrade = 73,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 32,
                    StudentID = 48,
                    Date = new DateTime(2025, 10, 1),
                    Surah = "الأنفال",
                    FromPage = 125,
                    ToPage = 127,
                    StudentGrade = 84,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 33,
                    StudentID = 85,
                    Date = new DateTime(2025, 9, 30),
                    Surah = "الأنعام",
                    FromPage = 455,
                    ToPage = 458,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 34,
                    StudentID = 27,
                    Date = new DateTime(2025, 9, 29),
                    Surah = "التوبة",
                    FromPage = 486,
                    ToPage = 488,
                    StudentGrade = 91,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 35,
                    StudentID = 50,
                    Date = new DateTime(2025, 9, 28),
                    Surah = "الأعراف",
                    FromPage = 19,
                    ToPage = 20,
                    StudentGrade = 91,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 36,
                    StudentID = 75,
                    Date = new DateTime(2025, 9, 27),
                    Surah = "البقرة",
                    FromPage = 94,
                    ToPage = 96,
                    StudentGrade = 88,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 37,
                    StudentID = 78,
                    Date = new DateTime(2025, 9, 26),
                    Surah = "الأنعام",
                    FromPage = 323,
                    ToPage = 325,
                    StudentGrade = 77,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 38,
                    StudentID = 66,
                    Date = new DateTime(2025, 9, 25),
                    Surah = "آل عمران",
                    FromPage = 318,
                    ToPage = 321,
                    StudentGrade = 92,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 39,
                    StudentID = 46,
                    Date = new DateTime(2025, 9, 24),
                    Surah = "الأنفال",
                    FromPage = 351,
                    ToPage = 354,
                    StudentGrade = 98,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 40,
                    StudentID = 12,
                    Date = new DateTime(2025, 9, 23),
                    Surah = "البقرة",
                    FromPage = 30,
                    ToPage = 33,
                    StudentGrade = 77,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 41,
                    StudentID = 43,
                    Date = new DateTime(2025, 9, 22),
                    Surah = "النساء",
                    FromPage = 146,
                    ToPage = 149,
                    StudentGrade = 76,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 42,
                    StudentID = 80,
                    Date = new DateTime(2025, 9, 21),
                    Surah = "النساء",
                    FromPage = 474,
                    ToPage = 476,
                    StudentGrade = 79,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 43,
                    StudentID = 1,
                    Date = new DateTime(2025, 9, 20),
                    Surah = "النساء",
                    FromPage = 196,
                    ToPage = 197,
                    StudentGrade = 84,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 44,
                    StudentID = 48,
                    Date = new DateTime(2025, 9, 19),
                    Surah = "آل عمران",
                    FromPage = 102,
                    ToPage = 103,
                    StudentGrade = 75,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 45,
                    StudentID = 97,
                    Date = new DateTime(2025, 9, 18),
                    Surah = "الأعراف",
                    FromPage = 187,
                    ToPage = 190,
                    StudentGrade = 91,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 46,
                    StudentID = 60,
                    Date = new DateTime(2025, 9, 17),
                    Surah = "النساء",
                    FromPage = 183,
                    ToPage = 186,
                    StudentGrade = 89,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 47,
                    StudentID = 4,
                    Date = new DateTime(2025, 9, 16),
                    Surah = "البقرة",
                    FromPage = 34,
                    ToPage = 35,
                    StudentGrade = 96,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 48,
                    StudentID = 80,
                    Date = new DateTime(2025, 9, 15),
                    Surah = "آل عمران",
                    FromPage = 440,
                    ToPage = 441,
                    StudentGrade = 99,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 49,
                    StudentID = 53,
                    Date = new DateTime(2025, 9, 14),
                    Surah = "آل عمران",
                    FromPage = 24,
                    ToPage = 27,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 50,
                    StudentID = 99,
                    Date = new DateTime(2025, 9, 13),
                    Surah = "المائدة",
                    FromPage = 307,
                    ToPage = 310,
                    StudentGrade = 88,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 51,
                    StudentID = 76,
                    Date = new DateTime(2025, 9, 12),
                    Surah = "النساء",
                    FromPage = 101,
                    ToPage = 104,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 52,
                    StudentID = 3,
                    Date = new DateTime(2025, 9, 11),
                    Surah = "البقرة",
                    FromPage = 276,
                    ToPage = 279,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 53,
                    StudentID = 63,
                    Date = new DateTime(2025, 9, 10),
                    Surah = "التوبة",
                    FromPage = 411,
                    ToPage = 412,
                    StudentGrade = 93,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 54,
                    StudentID = 51,
                    Date = new DateTime(2025, 9, 9),
                    Surah = "الأنفال",
                    FromPage = 135,
                    ToPage = 136,
                    StudentGrade = 90,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 55,
                    StudentID = 96,
                    Date = new DateTime(2025, 9, 8),
                    Surah = "البقرة",
                    FromPage = 267,
                    ToPage = 269,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 56,
                    StudentID = 9,
                    Date = new DateTime(2025, 9, 7),
                    Surah = "النساء",
                    FromPage = 306,
                    ToPage = 307,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 57,
                    StudentID = 3,
                    Date = new DateTime(2025, 9, 6),
                    Surah = "آل عمران",
                    FromPage = 491,
                    ToPage = 494,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 58,
                    StudentID = 28,
                    Date = new DateTime(2025, 9, 5),
                    Surah = "آل عمران",
                    FromPage = 498,
                    ToPage = 500,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 59,
                    StudentID = 47,
                    Date = new DateTime(2025, 9, 4),
                    Surah = "الأنعام",
                    FromPage = 188,
                    ToPage = 190,
                    StudentGrade = 73,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 60,
                    StudentID = 65,
                    Date = new DateTime(2025, 9, 3),
                    Surah = "الأعراف",
                    FromPage = 426,
                    ToPage = 427,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 61,
                    StudentID = 79,
                    Date = new DateTime(2025, 9, 2),
                    Surah = "البقرة",
                    FromPage = 415,
                    ToPage = 418,
                    StudentGrade = 97,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 62,
                    StudentID = 31,
                    Date = new DateTime(2025, 9, 1),
                    Surah = "الأنعام",
                    FromPage = 428,
                    ToPage = 430,
                    StudentGrade = 84,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 63,
                    StudentID = 73,
                    Date = new DateTime(2025, 8, 31),
                    Surah = "المائدة",
                    FromPage = 164,
                    ToPage = 165,
                    StudentGrade = 83,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 64,
                    StudentID = 84,
                    Date = new DateTime(2025, 8, 30),
                    Surah = "التوبة",
                    FromPage = 51,
                    ToPage = 53,
                    StudentGrade = 73,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 65,
                    StudentID = 64,
                    Date = new DateTime(2025, 8, 29),
                    Surah = "النساء",
                    FromPage = 279,
                    ToPage = 281,
                    StudentGrade = 77,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 66,
                    StudentID = 86,
                    Date = new DateTime(2025, 8, 28),
                    Surah = "البقرة",
                    FromPage = 480,
                    ToPage = 481,
                    StudentGrade = 72,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 67,
                    StudentID = 1,
                    Date = new DateTime(2025, 8, 27),
                    Surah = "آل عمران",
                    FromPage = 435,
                    ToPage = 436,
                    StudentGrade = 85,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 68,
                    StudentID = 98,
                    Date = new DateTime(2025, 8, 26),
                    Surah = "التوبة",
                    FromPage = 408,
                    ToPage = 409,
                    StudentGrade = 82,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 69,
                    StudentID = 5,
                    Date = new DateTime(2025, 8, 25),
                    Surah = "آل عمران",
                    FromPage = 40,
                    ToPage = 41,
                    StudentGrade = 76,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 70,
                    StudentID = 32,
                    Date = new DateTime(2025, 8, 24),
                    Surah = "البقرة",
                    FromPage = 161,
                    ToPage = 162,
                    StudentGrade = 70,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 71,
                    StudentID = 61,
                    Date = new DateTime(2025, 8, 23),
                    Surah = "الأنعام",
                    FromPage = 273,
                    ToPage = 276,
                    StudentGrade = 89,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 72,
                    StudentID = 19,
                    Date = new DateTime(2025, 8, 22),
                    Surah = "البقرة",
                    FromPage = 360,
                    ToPage = 361,
                    StudentGrade = 87,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 73,
                    StudentID = 70,
                    Date = new DateTime(2025, 8, 21),
                    Surah = "الأنعام",
                    FromPage = 32,
                    ToPage = 33,
                    StudentGrade = 90,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 74,
                    StudentID = 20,
                    Date = new DateTime(2025, 8, 20),
                    Surah = "النساء",
                    FromPage = 14,
                    ToPage = 15,
                    StudentGrade = 75,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 75,
                    StudentID = 100,
                    Date = new DateTime(2025, 8, 19),
                    Surah = "آل عمران",
                    FromPage = 410,
                    ToPage = 412,
                    StudentGrade = 72,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 76,
                    StudentID = 73,
                    Date = new DateTime(2025, 8, 18),
                    Surah = "آل عمران",
                    FromPage = 228,
                    ToPage = 230,
                    StudentGrade = 82,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 77,
                    StudentID = 94,
                    Date = new DateTime(2025, 8, 17),
                    Surah = "التوبة",
                    FromPage = 225,
                    ToPage = 227,
                    StudentGrade = 88,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 78,
                    StudentID = 20,
                    Date = new DateTime(2025, 8, 16),
                    Surah = "الأنفال",
                    FromPage = 471,
                    ToPage = 473,
                    StudentGrade = 95,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 79,
                    StudentID = 92,
                    Date = new DateTime(2025, 8, 15),
                    Surah = "الأعراف",
                    FromPage = 34,
                    ToPage = 35,
                    StudentGrade = 97,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 80,
                    StudentID = 19,
                    Date = new DateTime(2025, 8, 14),
                    Surah = "النساء",
                    FromPage = 415,
                    ToPage = 418,
                    StudentGrade = 92,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 81,
                    StudentID = 57,
                    Date = new DateTime(2025, 8, 13),
                    Surah = "المائدة",
                    FromPage = 213,
                    ToPage = 215,
                    StudentGrade = 72,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 82,
                    StudentID = 51,
                    Date = new DateTime(2025, 8, 12),
                    Surah = "التوبة",
                    FromPage = 196,
                    ToPage = 197,
                    StudentGrade = 74,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 83,
                    StudentID = 4,
                    Date = new DateTime(2025, 8, 11),
                    Surah = "آل عمران",
                    FromPage = 147,
                    ToPage = 150,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 84,
                    StudentID = 30,
                    Date = new DateTime(2025, 8, 10),
                    Surah = "المائدة",
                    FromPage = 352,
                    ToPage = 354,
                    StudentGrade = 87,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 85,
                    StudentID = 90,
                    Date = new DateTime(2025, 8, 9),
                    Surah = "الأعراف",
                    FromPage = 318,
                    ToPage = 321,
                    StudentGrade = 100,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 86,
                    StudentID = 35,
                    Date = new DateTime(2025, 8, 8),
                    Surah = "الأنعام",
                    FromPage = 385,
                    ToPage = 388,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 87,
                    StudentID = 21,
                    Date = new DateTime(2025, 8, 7),
                    Surah = "الأنفال",
                    FromPage = 217,
                    ToPage = 218,
                    StudentGrade = 76,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 88,
                    StudentID = 98,
                    Date = new DateTime(2025, 8, 6),
                    Surah = "الأعراف",
                    FromPage = 221,
                    ToPage = 224,
                    StudentGrade = 78,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 89,
                    StudentID = 60,
                    Date = new DateTime(2025, 8, 5),
                    Surah = "المائدة",
                    FromPage = 73,
                    ToPage = 75,
                    StudentGrade = 84,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 90,
                    StudentID = 66,
                    Date = new DateTime(2025, 8, 4),
                    Surah = "الأنفال",
                    FromPage = 299,
                    ToPage = 302,
                    StudentGrade = 99,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 91,
                    StudentID = 33,
                    Date = new DateTime(2025, 8, 3),
                    Surah = "التوبة",
                    FromPage = 432,
                    ToPage = 435,
                    StudentGrade = 73,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 92,
                    StudentID = 28,
                    Date = new DateTime(2025, 8, 2),
                    Surah = "التوبة",
                    FromPage = 390,
                    ToPage = 392,
                    StudentGrade = 97,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 93,
                    StudentID = 80,
                    Date = new DateTime(2025, 8, 1),
                    Surah = "الأنفال",
                    FromPage = 384,
                    ToPage = 387,
                    StudentGrade = 86,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 94,
                    StudentID = 53,
                    Date = new DateTime(2025, 7, 31),
                    Surah = "النساء",
                    FromPage = 93,
                    ToPage = 95,
                    StudentGrade = 95,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 95,
                    StudentID = 67,
                    Date = new DateTime(2025, 7, 30),
                    Surah = "البقرة",
                    FromPage = 169,
                    ToPage = 170,
                    StudentGrade = 86,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 96,
                    StudentID = 47,
                    Date = new DateTime(2025, 7, 29),
                    Surah = "البقرة",
                    FromPage = 367,
                    ToPage = 370,
                    StudentGrade = 94,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 97,
                    StudentID = 1,
                    Date = new DateTime(2025, 7, 28),
                    Surah = "التوبة",
                    FromPage = 425,
                    ToPage = 427,
                    StudentGrade = 72,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 98,
                    StudentID = 53,
                    Date = new DateTime(2025, 7, 27),
                    Surah = "الأعراف",
                    FromPage = 61,
                    ToPage = 64,
                    StudentGrade = 76,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 99,
                    StudentID = 13,
                    Date = new DateTime(2025, 7, 26),
                    Surah = "النساء",
                    FromPage = 380,
                    ToPage = 382,
                    StudentGrade = 83,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 100,
                    StudentID = 15,
                    Date = new DateTime(2025, 7, 25),
                    Surah = "التوبة",
                    FromPage = 349,
                    ToPage = 352,
                    StudentGrade = 100,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 101,
                    StudentID = 38,
                    Date = new DateTime(2025, 7, 24),
                    Surah = "الأعراف",
                    FromPage = 291,
                    ToPage = 293,
                    StudentGrade = 96,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 102,
                    StudentID = 96,
                    Date = new DateTime(2025, 7, 23),
                    Surah = "النساء",
                    FromPage = 364,
                    ToPage = 365,
                    StudentGrade = 76,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 103,
                    StudentID = 43,
                    Date = new DateTime(2025, 7, 22),
                    Surah = "المائدة",
                    FromPage = 24,
                    ToPage = 26,
                    StudentGrade = 96,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 104,
                    StudentID = 71,
                    Date = new DateTime(2025, 7, 21),
                    Surah = "الأعراف",
                    FromPage = 416,
                    ToPage = 418,
                    StudentGrade = 83,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 105,
                    StudentID = 10,
                    Date = new DateTime(2025, 7, 20),
                    Surah = "البقرة",
                    FromPage = 220,
                    ToPage = 221,
                    StudentGrade = 92,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 106,
                    StudentID = 85,
                    Date = new DateTime(2025, 7, 19),
                    Surah = "النساء",
                    FromPage = 385,
                    ToPage = 387,
                    StudentGrade = 81,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 107,
                    StudentID = 44,
                    Date = new DateTime(2025, 7, 18),
                    Surah = "التوبة",
                    FromPage = 97,
                    ToPage = 100,
                    StudentGrade = 99,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 108,
                    StudentID = 5,
                    Date = new DateTime(2025, 7, 17),
                    Surah = "الأنعام",
                    FromPage = 345,
                    ToPage = 346,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 109,
                    StudentID = 93,
                    Date = new DateTime(2025, 7, 16),
                    Surah = "التوبة",
                    FromPage = 195,
                    ToPage = 197,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 110,
                    StudentID = 55,
                    Date = new DateTime(2025, 7, 15),
                    Surah = "الأعراف",
                    FromPage = 245,
                    ToPage = 246,
                    StudentGrade = 86,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 111,
                    StudentID = 82,
                    Date = new DateTime(2025, 7, 14),
                    Surah = "الأعراف",
                    FromPage = 11,
                    ToPage = 13,
                    StudentGrade = 75,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 112,
                    StudentID = 66,
                    Date = new DateTime(2025, 7, 13),
                    Surah = "المائدة",
                    FromPage = 439,
                    ToPage = 442,
                    StudentGrade = 96,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 113,
                    StudentID = 75,
                    Date = new DateTime(2025, 7, 12),
                    Surah = "التوبة",
                    FromPage = 183,
                    ToPage = 185,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 114,
                    StudentID = 92,
                    Date = new DateTime(2025, 7, 11),
                    Surah = "البقرة",
                    FromPage = 451,
                    ToPage = 454,
                    StudentGrade = 100,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 115,
                    StudentID = 44,
                    Date = new DateTime(2025, 7, 10),
                    Surah = "التوبة",
                    FromPage = 191,
                    ToPage = 194,
                    StudentGrade = 90,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 116,
                    StudentID = 94,
                    Date = new DateTime(2025, 7, 9),
                    Surah = "الأنعام",
                    FromPage = 371,
                    ToPage = 372,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 117,
                    StudentID = 2,
                    Date = new DateTime(2025, 7, 8),
                    Surah = "النساء",
                    FromPage = 413,
                    ToPage = 414,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 118,
                    StudentID = 68,
                    Date = new DateTime(2025, 7, 7),
                    Surah = "آل عمران",
                    FromPage = 197,
                    ToPage = 200,
                    StudentGrade = 77,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 119,
                    StudentID = 18,
                    Date = new DateTime(2025, 7, 6),
                    Surah = "التوبة",
                    FromPage = 154,
                    ToPage = 157,
                    StudentGrade = 99,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 120,
                    StudentID = 70,
                    Date = new DateTime(2025, 7, 5),
                    Surah = "المائدة",
                    FromPage = 483,
                    ToPage = 486,
                    StudentGrade = 95,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 121,
                    StudentID = 54,
                    Date = new DateTime(2025, 7, 4),
                    Surah = "الأنفال",
                    FromPage = 184,
                    ToPage = 185,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 122,
                    StudentID = 27,
                    Date = new DateTime(2025, 7, 3),
                    Surah = "البقرة",
                    FromPage = 237,
                    ToPage = 239,
                    StudentGrade = 93,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 123,
                    StudentID = 31,
                    Date = new DateTime(2025, 7, 2),
                    Surah = "الأنعام",
                    FromPage = 347,
                    ToPage = 349,
                    StudentGrade = 80,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 124,
                    StudentID = 68,
                    Date = new DateTime(2025, 7, 1),
                    Surah = "آل عمران",
                    FromPage = 34,
                    ToPage = 36,
                    StudentGrade = 95,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 125,
                    StudentID = 96,
                    Date = new DateTime(2025, 6, 30),
                    Surah = "التوبة",
                    FromPage = 46,
                    ToPage = 49,
                    StudentGrade = 89,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 126,
                    StudentID = 64,
                    Date = new DateTime(2025, 6, 29),
                    Surah = "النساء",
                    FromPage = 360,
                    ToPage = 363,
                    StudentGrade = 94,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 127,
                    StudentID = 95,
                    Date = new DateTime(2025, 6, 28),
                    Surah = "الأنفال",
                    FromPage = 459,
                    ToPage = 460,
                    StudentGrade = 82,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 128,
                    StudentID = 5,
                    Date = new DateTime(2025, 6, 27),
                    Surah = "الأعراف",
                    FromPage = 434,
                    ToPage = 436,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 129,
                    StudentID = 23,
                    Date = new DateTime(2025, 6, 26),
                    Surah = "الأنعام",
                    FromPage = 456,
                    ToPage = 457,
                    StudentGrade = 94,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 130,
                    StudentID = 36,
                    Date = new DateTime(2025, 6, 25),
                    Surah = "المائدة",
                    FromPage = 223,
                    ToPage = 226,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 131,
                    StudentID = 100,
                    Date = new DateTime(2025, 6, 24),
                    Surah = "آل عمران",
                    FromPage = 130,
                    ToPage = 132,
                    StudentGrade = 71,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 132,
                    StudentID = 12,
                    Date = new DateTime(2025, 6, 23),
                    Surah = "الأنفال",
                    FromPage = 472,
                    ToPage = 475,
                    StudentGrade = 94,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 133,
                    StudentID = 16,
                    Date = new DateTime(2025, 6, 22),
                    Surah = "الأنعام",
                    FromPage = 207,
                    ToPage = 209,
                    StudentGrade = 84,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 134,
                    StudentID = 14,
                    Date = new DateTime(2025, 6, 21),
                    Surah = "التوبة",
                    FromPage = 360,
                    ToPage = 363,
                    StudentGrade = 75,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 135,
                    StudentID = 56,
                    Date = new DateTime(2025, 6, 20),
                    Surah = "الأنعام",
                    FromPage = 36,
                    ToPage = 38,
                    StudentGrade = 79,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 136,
                    StudentID = 84,
                    Date = new DateTime(2025, 6, 19),
                    Surah = "الأنفال",
                    FromPage = 36,
                    ToPage = 38,
                    StudentGrade = 82,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 137,
                    StudentID = 67,
                    Date = new DateTime(2025, 6, 18),
                    Surah = "الأنعام",
                    FromPage = 263,
                    ToPage = 264,
                    StudentGrade = 90,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 138,
                    StudentID = 15,
                    Date = new DateTime(2025, 6, 17),
                    Surah = "الأنعام",
                    FromPage = 239,
                    ToPage = 242,
                    StudentGrade = 83,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 139,
                    StudentID = 67,
                    Date = new DateTime(2025, 6, 16),
                    Surah = "التوبة",
                    FromPage = 370,
                    ToPage = 372,
                    StudentGrade = 73,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 140,
                    StudentID = 50,
                    Date = new DateTime(2025, 6, 15),
                    Surah = "آل عمران",
                    FromPage = 36,
                    ToPage = 38,
                    StudentGrade = 88,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 141,
                    StudentID = 83,
                    Date = new DateTime(2025, 6, 14),
                    Surah = "النساء",
                    FromPage = 26,
                    ToPage = 27,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 142,
                    StudentID = 41,
                    Date = new DateTime(2025, 6, 13),
                    Surah = "البقرة",
                    FromPage = 184,
                    ToPage = 187,
                    StudentGrade = 92,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 143,
                    StudentID = 84,
                    Date = new DateTime(2025, 6, 12),
                    Surah = "الأنعام",
                    FromPage = 374,
                    ToPage = 376,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 144,
                    StudentID = 64,
                    Date = new DateTime(2025, 6, 11),
                    Surah = "الأعراف",
                    FromPage = 180,
                    ToPage = 181,
                    StudentGrade = 71,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 145,
                    StudentID = 12,
                    Date = new DateTime(2025, 6, 10),
                    Surah = "المائدة",
                    FromPage = 316,
                    ToPage = 317,
                    StudentGrade = 88,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 146,
                    StudentID = 80,
                    Date = new DateTime(2025, 6, 9),
                    Surah = "التوبة",
                    FromPage = 147,
                    ToPage = 150,
                    StudentGrade = 99,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 147,
                    StudentID = 33,
                    Date = new DateTime(2025, 6, 8),
                    Surah = "الأنفال",
                    FromPage = 14,
                    ToPage = 17,
                    StudentGrade = 82,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 148,
                    StudentID = 92,
                    Date = new DateTime(2025, 6, 7),
                    Surah = "النساء",
                    FromPage = 459,
                    ToPage = 461,
                    StudentGrade = 70,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 149,
                    StudentID = 66,
                    Date = new DateTime(2025, 6, 6),
                    Surah = "البقرة",
                    FromPage = 351,
                    ToPage = 354,
                    StudentGrade = 73,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 150,
                    StudentID = 30,
                    Date = new DateTime(2025, 6, 5),
                    Surah = "التوبة",
                    FromPage = 45,
                    ToPage = 46,
                    StudentGrade = 94,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 151,
                    StudentID = 89,
                    Date = new DateTime(2025, 6, 4),
                    Surah = "البقرة",
                    FromPage = 451,
                    ToPage = 453,
                    StudentGrade = 83,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 152,
                    StudentID = 15,
                    Date = new DateTime(2025, 6, 3),
                    Surah = "النساء",
                    FromPage = 435,
                    ToPage = 438,
                    StudentGrade = 96,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 153,
                    StudentID = 88,
                    Date = new DateTime(2025, 6, 2),
                    Surah = "التوبة",
                    FromPage = 464,
                    ToPage = 466,
                    StudentGrade = 81,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 154,
                    StudentID = 95,
                    Date = new DateTime(2025, 6, 1),
                    Surah = "التوبة",
                    FromPage = 154,
                    ToPage = 157,
                    StudentGrade = 95,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 155,
                    StudentID = 26,
                    Date = new DateTime(2025, 5, 31),
                    Surah = "الأعراف",
                    FromPage = 33,
                    ToPage = 35,
                    StudentGrade = 74,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 156,
                    StudentID = 56,
                    Date = new DateTime(2025, 5, 30),
                    Surah = "الأنفال",
                    FromPage = 110,
                    ToPage = 112,
                    StudentGrade = 85,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 157,
                    StudentID = 34,
                    Date = new DateTime(2025, 5, 29),
                    Surah = "البقرة",
                    FromPage = 335,
                    ToPage = 336,
                    StudentGrade = 80,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 158,
                    StudentID = 37,
                    Date = new DateTime(2025, 5, 28),
                    Surah = "النساء",
                    FromPage = 173,
                    ToPage = 174,
                    StudentGrade = 91,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 159,
                    StudentID = 24,
                    Date = new DateTime(2025, 5, 27),
                    Surah = "آل عمران",
                    FromPage = 7,
                    ToPage = 8,
                    StudentGrade = 88,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 160,
                    StudentID = 28,
                    Date = new DateTime(2025, 5, 26),
                    Surah = "التوبة",
                    FromPage = 156,
                    ToPage = 159,
                    StudentGrade = 95,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 161,
                    StudentID = 80,
                    Date = new DateTime(2025, 5, 25),
                    Surah = "النساء",
                    FromPage = 422,
                    ToPage = 424,
                    StudentGrade = 71,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 162,
                    StudentID = 23,
                    Date = new DateTime(2025, 5, 24),
                    Surah = "آل عمران",
                    FromPage = 208,
                    ToPage = 211,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 163,
                    StudentID = 42,
                    Date = new DateTime(2025, 5, 23),
                    Surah = "المائدة",
                    FromPage = 208,
                    ToPage = 209,
                    StudentGrade = 95,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 164,
                    StudentID = 88,
                    Date = new DateTime(2025, 5, 22),
                    Surah = "الأنفال",
                    FromPage = 38,
                    ToPage = 39,
                    StudentGrade = 77,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 165,
                    StudentID = 40,
                    Date = new DateTime(2025, 5, 21),
                    Surah = "البقرة",
                    FromPage = 79,
                    ToPage = 80,
                    StudentGrade = 79,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 166,
                    StudentID = 44,
                    Date = new DateTime(2025, 5, 20),
                    Surah = "التوبة",
                    FromPage = 262,
                    ToPage = 263,
                    StudentGrade = 98,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 167,
                    StudentID = 48,
                    Date = new DateTime(2025, 5, 19),
                    Surah = "البقرة",
                    FromPage = 359,
                    ToPage = 361,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 168,
                    StudentID = 38,
                    Date = new DateTime(2025, 5, 18),
                    Surah = "الأنعام",
                    FromPage = 281,
                    ToPage = 282,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 169,
                    StudentID = 77,
                    Date = new DateTime(2025, 5, 17),
                    Surah = "الأنفال",
                    FromPage = 302,
                    ToPage = 304,
                    StudentGrade = 95,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 170,
                    StudentID = 45,
                    Date = new DateTime(2025, 5, 16),
                    Surah = "الأنعام",
                    FromPage = 211,
                    ToPage = 213,
                    StudentGrade = 75,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 171,
                    StudentID = 22,
                    Date = new DateTime(2025, 5, 15),
                    Surah = "آل عمران",
                    FromPage = 204,
                    ToPage = 206,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 172,
                    StudentID = 3,
                    Date = new DateTime(2025, 5, 14),
                    Surah = "المائدة",
                    FromPage = 233,
                    ToPage = 236,
                    StudentGrade = 73,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 173,
                    StudentID = 48,
                    Date = new DateTime(2025, 5, 13),
                    Surah = "الأنعام",
                    FromPage = 197,
                    ToPage = 199,
                    StudentGrade = 71,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 174,
                    StudentID = 35,
                    Date = new DateTime(2025, 5, 12),
                    Surah = "الأنعام",
                    FromPage = 37,
                    ToPage = 38,
                    StudentGrade = 76,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 175,
                    StudentID = 90,
                    Date = new DateTime(2025, 5, 11),
                    Surah = "النساء",
                    FromPage = 5,
                    ToPage = 8,
                    StudentGrade = 84,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 176,
                    StudentID = 22,
                    Date = new DateTime(2025, 5, 10),
                    Surah = "البقرة",
                    FromPage = 430,
                    ToPage = 432,
                    StudentGrade = 90,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 177,
                    StudentID = 93,
                    Date = new DateTime(2025, 5, 9),
                    Surah = "التوبة",
                    FromPage = 493,
                    ToPage = 494,
                    StudentGrade = 92,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 178,
                    StudentID = 86,
                    Date = new DateTime(2025, 5, 8),
                    Surah = "النساء",
                    FromPage = 303,
                    ToPage = 305,
                    StudentGrade = 88,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 179,
                    StudentID = 48,
                    Date = new DateTime(2025, 5, 7),
                    Surah = "المائدة",
                    FromPage = 268,
                    ToPage = 270,
                    StudentGrade = 97,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 180,
                    StudentID = 48,
                    Date = new DateTime(2025, 5, 6),
                    Surah = "المائدة",
                    FromPage = 244,
                    ToPage = 247,
                    StudentGrade = 93,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 181,
                    StudentID = 21,
                    Date = new DateTime(2025, 5, 5),
                    Surah = "آل عمران",
                    FromPage = 428,
                    ToPage = 429,
                    StudentGrade = 87,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 182,
                    StudentID = 2,
                    Date = new DateTime(2025, 5, 4),
                    Surah = "البقرة",
                    FromPage = 176,
                    ToPage = 178,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 183,
                    StudentID = 8,
                    Date = new DateTime(2025, 5, 3),
                    Surah = "البقرة",
                    FromPage = 21,
                    ToPage = 24,
                    StudentGrade = 92,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 184,
                    StudentID = 44,
                    Date = new DateTime(2025, 5, 2),
                    Surah = "الأنفال",
                    FromPage = 224,
                    ToPage = 226,
                    StudentGrade = 100,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 185,
                    StudentID = 73,
                    Date = new DateTime(2025, 5, 1),
                    Surah = "النساء",
                    FromPage = 431,
                    ToPage = 432,
                    StudentGrade = 87,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 186,
                    StudentID = 97,
                    Date = new DateTime(2025, 4, 30),
                    Surah = "المائدة",
                    FromPage = 225,
                    ToPage = 226,
                    StudentGrade = 100,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 187,
                    StudentID = 53,
                    Date = new DateTime(2025, 4, 29),
                    Surah = "الأنعام",
                    FromPage = 46,
                    ToPage = 48,
                    StudentGrade = 73,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 188,
                    StudentID = 14,
                    Date = new DateTime(2025, 4, 28),
                    Surah = "البقرة",
                    FromPage = 36,
                    ToPage = 37,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 189,
                    StudentID = 61,
                    Date = new DateTime(2025, 4, 27),
                    Surah = "آل عمران",
                    FromPage = 136,
                    ToPage = 138,
                    StudentGrade = 100,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 190,
                    StudentID = 43,
                    Date = new DateTime(2025, 4, 26),
                    Surah = "الأعراف",
                    FromPage = 484,
                    ToPage = 487,
                    StudentGrade = 86,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 191,
                    StudentID = 30,
                    Date = new DateTime(2025, 4, 25),
                    Surah = "التوبة",
                    FromPage = 69,
                    ToPage = 72,
                    StudentGrade = 74,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 192,
                    StudentID = 11,
                    Date = new DateTime(2025, 4, 24),
                    Surah = "التوبة",
                    FromPage = 291,
                    ToPage = 293,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 193,
                    StudentID = 33,
                    Date = new DateTime(2025, 4, 23),
                    Surah = "النساء",
                    FromPage = 418,
                    ToPage = 421,
                    StudentGrade = 73,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 194,
                    StudentID = 16,
                    Date = new DateTime(2025, 4, 22),
                    Surah = "المائدة",
                    FromPage = 23,
                    ToPage = 26,
                    StudentGrade = 88,
                    Appreciation = "مقبول"
                },
                new DailyMemorization
                {
                    Id = 195,
                    StudentID = 8,
                    Date = new DateTime(2025, 4, 21),
                    Surah = "النساء",
                    FromPage = 294,
                    ToPage = 296,
                    StudentGrade = 79,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 196,
                    StudentID = 60,
                    Date = new DateTime(2025, 4, 20),
                    Surah = "الأنفال",
                    FromPage = 347,
                    ToPage = 349,
                    StudentGrade = 100,
                    Appreciation = "جيد جدًا"
                },
                new DailyMemorization
                {
                    Id = 197,
                    StudentID = 18,
                    Date = new DateTime(2025, 4, 19),
                    Surah = "البقرة",
                    FromPage = 15,
                    ToPage = 16,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 198,
                    StudentID = 66,
                    Date = new DateTime(2025, 4, 18),
                    Surah = "المائدة",
                    FromPage = 270,
                    ToPage = 273,
                    StudentGrade = 90,
                    Appreciation = "جيد"
                },
                new DailyMemorization
                {
                    Id = 199,
                    StudentID = 86,
                    Date = new DateTime(2025, 4, 17),
                    Surah = "التوبة",
                    FromPage = 99,
                    ToPage = 101,
                    StudentGrade = 95,
                    Appreciation = "ممتاز"
                },
                new DailyMemorization
                {
                    Id = 200,
                    StudentID = 5,
                    Date = new DateTime(2025, 4, 16),
                    Surah = "المائدة",
                    FromPage = 129,
                    ToPage = 132,
                    StudentGrade = 94,
                    Appreciation = "مقبول"
                }
            );
        }
    }
}
