using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
using System;
using System.Collections.Generic;

namespace Ratel_Api.Configurations
{
    public class DailyReviewConfiguration : IEntityTypeConfiguration<DailyReview>
    {
        public void Configure(EntityTypeBuilder<DailyReview> builder)
        {
            builder.HasData(
                new DailyReview
                {
                    Id = 1,
                    StudentID = 6,
                    Date = new DateOnly(2025, 11, 1),
                    Surah = "الأنفال",
                    FromNumber = 198,
                    ToNumber = 199,
                    StudentGrade = 72,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 2,
                    StudentID = 95,
                    Date = new DateOnly(2025, 10, 31),
                    Surah = "النساء",
                    FromNumber = 63,
                    ToNumber = 64,
                    StudentGrade = 85,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 3,
                    StudentID = 87,
                    Date = new DateOnly(2025, 10, 30),
                    Surah = "النساء",
                    FromNumber = 133,
                    ToNumber = 137,
                    StudentGrade = 80,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 4,
                    StudentID = 42,
                    Date = new DateOnly(2025, 10, 29),
                    Surah = "الفاتحة",
                    FromNumber = 13,
                    ToNumber = 17,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 5,
                    StudentID = 2,
                    Date = new DateOnly(2025, 10, 28),
                    Surah = "آل عمران",
                    FromNumber = 91,
                    ToNumber = 93,
                    StudentGrade = 98,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 6,
                    StudentID = 40,
                    Date = new DateOnly(2025, 10, 27),
                    Surah = "المائدة",
                    FromNumber = 121,
                    ToNumber = 122,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 7,
                    StudentID = 6,
                    Date = new DateOnly(2025, 10, 26),
                    Surah = "البقرة",
                    FromNumber = 135,
                    ToNumber = 139,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 8,
                    StudentID = 28,
                    Date = new DateOnly(2025, 10, 25),
                    Surah = "التوبة",
                    FromNumber = 152,
                    ToNumber = 156,
                    StudentGrade = 83,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 9,
                    StudentID = 62,
                    Date = new DateOnly(2025, 10, 24),
                    Surah = "الأنعام",
                    FromNumber = 73,
                    ToNumber = 77,
                    StudentGrade = 82,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 10,
                    StudentID = 50,
                    Date = new DateOnly(2025, 10, 23),
                    Surah = "الأنفال",
                    FromNumber = 100,
                    ToNumber = 105,
                    StudentGrade = 74,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 11,
                    StudentID = 38,
                    Date = new DateOnly(2025, 10, 22),
                    Surah = "الأعراف",
                    FromNumber = 185,
                    ToNumber = 187,
                    StudentGrade = 82,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 12,
                    StudentID = 78,
                    Date = new DateOnly(2025, 10, 21),
                    Surah = "التوبة",
                    FromNumber = 4,
                    ToNumber = 6,
                    StudentGrade = 98,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 13,
                    StudentID = 6,
                    Date = new DateOnly(2025, 10, 20),
                    Surah = "البقرة",
                    FromNumber = 98,
                    ToNumber = 101,
                    StudentGrade = 77,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 14,
                    StudentID = 37,
                    Date = new DateOnly(2025, 10, 19),
                    Surah = "الفاتحة",
                    FromNumber = 113,
                    ToNumber = 115,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 15,
                    StudentID = 57,
                    Date = new DateOnly(2025, 10, 18),
                    Surah = "التوبة",
                    FromNumber = 1,
                    ToNumber = 4,
                    StudentGrade = 98,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 16,
                    StudentID = 62,
                    Date = new DateOnly(2025, 10, 17),
                    Surah = "النساء",
                    FromNumber = 186,
                    ToNumber = 188,
                    StudentGrade = 91,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 17,
                    StudentID = 60,
                    Date = new DateOnly(2025, 10, 16),
                    Surah = "المائدة",
                    FromNumber = 137,
                    ToNumber = 140,
                    StudentGrade = 87,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 18,
                    StudentID = 25,
                    Date = new DateOnly(2025, 10, 15),
                    Surah = "النساء",
                    FromNumber = 185,
                    ToNumber = 189,
                    StudentGrade = 86,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 19,
                    StudentID = 49,
                    Date = new DateOnly(2025, 10, 14),
                    Surah = "النساء",
                    FromNumber = 21,
                    ToNumber = 23,
                    StudentGrade = 90,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 20,
                    StudentID = 64,
                    Date = new DateOnly(2025, 10, 13),
                    Surah = "الأنفال",
                    FromNumber = 127,
                    ToNumber = 131,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 21,
                    StudentID = 20,
                    Date = new DateOnly(2025, 10, 12),
                    Surah = "التوبة",
                    FromNumber = 142,
                    ToNumber = 143,
                    StudentGrade = 86,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 22,
                    StudentID = 85,
                    Date = new DateOnly(2025, 10, 11),
                    Surah = "المائدة",
                    FromNumber = 8,
                    ToNumber = 11,
                    StudentGrade = 73,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 23,
                    StudentID = 43,
                    Date = new DateOnly(2025, 10, 10),
                    Surah = "الأعراف",
                    FromNumber = 12,
                    ToNumber = 16,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 24,
                    StudentID = 75,
                    Date = new DateOnly(2025, 10, 9),
                    Surah = "البقرة",
                    FromNumber = 190,
                    ToNumber = 191,
                    StudentGrade = 82,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 25,
                    StudentID = 74,
                    Date = new DateOnly(2025, 10, 8),
                    Surah = "الأنعام",
                    FromNumber = 158,
                    ToNumber = 160,
                    StudentGrade = 88,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 26,
                    StudentID = 56,
                    Date = new DateOnly(2025, 10, 7),
                    Surah = "الأنفال",
                    FromNumber = 1,
                    ToNumber = 4,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 27,
                    StudentID = 21,
                    Date = new DateOnly(2025, 10, 6),
                    Surah = "التوبة",
                    FromNumber = 59,
                    ToNumber = 62,
                    StudentGrade = 93,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 28,
                    StudentID = 7,
                    Date = new DateOnly(2025, 10, 5),
                    Surah = "الفاتحة",
                    FromNumber = 53,
                    ToNumber = 54,
                    StudentGrade = 87,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 29,
                    StudentID = 76,
                    Date = new DateOnly(2025, 10, 4),
                    Surah = "الأنعام",
                    FromNumber = 55,
                    ToNumber = 58,
                    StudentGrade = 77,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 30,
                    StudentID = 35,
                    Date = new DateOnly(2025, 10, 3),
                    Surah = "الأعراف",
                    FromNumber = 74,
                    ToNumber = 75,
                    StudentGrade = 80,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 31,
                    StudentID = 94,
                    Date = new DateOnly(2025, 10, 2),
                    Surah = "التوبة",
                    FromNumber = 151,
                    ToNumber = 155,
                    StudentGrade = 88,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 32,
                    StudentID = 33,
                    Date = new DateOnly(2025, 10, 1),
                    Surah = "الأنفال",
                    FromNumber = 170,
                    ToNumber = 174,
                    StudentGrade = 73,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 33,
                    StudentID = 82,
                    Date = new DateOnly(2025, 9, 30),
                    Surah = "المائدة",
                    FromNumber = 57,
                    ToNumber = 58,
                    StudentGrade = 93,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 34,
                    StudentID = 96,
                    Date = new DateOnly(2025, 9, 29),
                    Surah = "المائدة",
                    FromNumber = 81,
                    ToNumber = 85,
                    StudentGrade = 81,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 35,
                    StudentID = 90,
                    Date = new DateOnly(2025, 9, 28),
                    Surah = "النساء",
                    FromNumber = 95,
                    ToNumber = 99,
                    StudentGrade = 81,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 36,
                    StudentID = 70,
                    Date = new DateOnly(2025, 9, 27),
                    Surah = "آل عمران",
                    FromNumber = 45,
                    ToNumber = 46,
                    StudentGrade = 96,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 37,
                    StudentID = 26,
                    Date = new DateOnly(2025, 9, 26),
                    Surah = "الأنعام",
                    FromNumber = 98,
                    ToNumber = 100,
                    StudentGrade = 97,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 38,
                    StudentID = 62,
                    Date = new DateOnly(2025, 9, 25),
                    Surah = "المائدة",
                    FromNumber = 195,
                    ToNumber = 200,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 39,
                    StudentID = 12,
                    Date = new DateOnly(2025, 9, 24),
                    Surah = "التوبة",
                    FromNumber = 153,
                    ToNumber = 158,
                    StudentGrade = 73,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 40,
                    StudentID = 78,
                    Date = new DateOnly(2025, 9, 23),
                    Surah = "البقرة",
                    FromNumber = 150,
                    ToNumber = 151,
                    StudentGrade = 86,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 41,
                    StudentID = 87,
                    Date = new DateOnly(2025, 9, 22),
                    Surah = "آل عمران",
                    FromNumber = 131,
                    ToNumber = 133,
                    StudentGrade = 78,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 42,
                    StudentID = 36,
                    Date = new DateOnly(2025, 9, 21),
                    Surah = "الأنعام",
                    FromNumber = 124,
                    ToNumber = 128,
                    StudentGrade = 93,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 43,
                    StudentID = 21,
                    Date = new DateOnly(2025, 9, 20),
                    Surah = "المائدة",
                    FromNumber = 175,
                    ToNumber = 178,
                    StudentGrade = 100,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 44,
                    StudentID = 23,
                    Date = new DateOnly(2025, 9, 19),
                    Surah = "آل عمران",
                    FromNumber = 4,
                    ToNumber = 6,
                    StudentGrade = 79,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 45,
                    StudentID = 100,
                    Date = new DateOnly(2025, 9, 18),
                    Surah = "البقرة",
                    FromNumber = 3,
                    ToNumber = 8,
                    StudentGrade = 96,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 46,
                    StudentID = 54,
                    Date = new DateOnly(2025, 9, 17),
                    Surah = "الفاتحة",
                    FromNumber = 150,
                    ToNumber = 151,
                    StudentGrade = 71,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 47,
                    StudentID = 85,
                    Date = new DateOnly(2025, 9, 16),
                    Surah = "المائدة",
                    FromNumber = 153,
                    ToNumber = 158,
                    StudentGrade = 86,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 48,
                    StudentID = 29,
                    Date = new DateOnly(2025, 9, 15),
                    Surah = "آل عمران",
                    FromNumber = 116,
                    ToNumber = 119,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 49,
                    StudentID = 53,
                    Date = new DateOnly(2025, 9, 14),
                    Surah = "الفاتحة",
                    FromNumber = 120,
                    ToNumber = 121,
                    StudentGrade = 94,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 50,
                    StudentID = 81,
                    Date = new DateOnly(2025, 9, 13),
                    Surah = "الأعراف",
                    FromNumber = 13,
                    ToNumber = 16,
                    StudentGrade = 87,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 51,
                    StudentID = 40,
                    Date = new DateOnly(2025, 9, 12),
                    Surah = "الأعراف",
                    FromNumber = 37,
                    ToNumber = 41,
                    StudentGrade = 75,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 52,
                    StudentID = 90,
                    Date = new DateOnly(2025, 9, 11),
                    Surah = "الأنعام",
                    FromNumber = 114,
                    ToNumber = 115,
                    StudentGrade = 77,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 53,
                    StudentID = 73,
                    Date = new DateOnly(2025, 9, 10),
                    Surah = "الأعراف",
                    FromNumber = 38,
                    ToNumber = 39,
                    StudentGrade = 74,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 54,
                    StudentID = 70,
                    Date = new DateOnly(2025, 9, 9),
                    Surah = "النساء",
                    FromNumber = 76,
                    ToNumber = 79,
                    StudentGrade = 88,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 55,
                    StudentID = 75,
                    Date = new DateOnly(2025, 9, 8),
                    Surah = "الأعراف",
                    FromNumber = 80,
                    ToNumber = 82,
                    StudentGrade = 84,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 56,
                    StudentID = 79,
                    Date = new DateOnly(2025, 9, 7),
                    Surah = "الفاتحة",
                    FromNumber = 24,
                    ToNumber = 27,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 57,
                    StudentID = 83,
                    Date = new DateOnly(2025, 9, 6),
                    Surah = "آل عمران",
                    FromNumber = 67,
                    ToNumber = 69,
                    StudentGrade = 91,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 58,
                    StudentID = 77,
                    Date = new DateOnly(2025, 9, 5),
                    Surah = "آل عمران",
                    FromNumber = 91,
                    ToNumber = 92,
                    StudentGrade = 99,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 59,
                    StudentID = 27,
                    Date = new DateOnly(2025, 9, 4),
                    Surah = "التوبة",
                    FromNumber = 149,
                    ToNumber = 154,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 60,
                    StudentID = 25,
                    Date = new DateOnly(2025, 9, 3),
                    Surah = "الأنعام",
                    FromNumber = 110,
                    ToNumber = 114,
                    StudentGrade = 95,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 61,
                    StudentID = 100,
                    Date = new DateOnly(2025, 9, 2),
                    Surah = "آل عمران",
                    FromNumber = 69,
                    ToNumber = 70,
                    StudentGrade = 71,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 62,
                    StudentID = 7,
                    Date = new DateOnly(2025, 9, 1),
                    Surah = "آل عمران",
                    FromNumber = 33,
                    ToNumber = 38,
                    StudentGrade = 89,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 63,
                    StudentID = 34,
                    Date = new DateOnly(2025, 8, 31),
                    Surah = "آل عمران",
                    FromNumber = 197,
                    ToNumber = 201,
                    StudentGrade = 72,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 64,
                    StudentID = 72,
                    Date = new DateOnly(2025, 8, 30),
                    Surah = "الأنعام",
                    FromNumber = 64,
                    ToNumber = 65,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 65,
                    StudentID = 44,
                    Date = new DateOnly(2025, 8, 29),
                    Surah = "البقرة",
                    FromNumber = 164,
                    ToNumber = 168,
                    StudentGrade = 95,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 66,
                    StudentID = 5,
                    Date = new DateOnly(2025, 8, 28),
                    Surah = "الأعراف",
                    FromNumber = 4,
                    ToNumber = 8,
                    StudentGrade = 94,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 67,
                    StudentID = 25,
                    Date = new DateOnly(2025, 8, 27),
                    Surah = "النساء",
                    FromNumber = 2,
                    ToNumber = 3,
                    StudentGrade = 92,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 68,
                    StudentID = 73,
                    Date = new DateOnly(2025, 8, 26),
                    Surah = "الأعراف",
                    FromNumber = 186,
                    ToNumber = 188,
                    StudentGrade = 77,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 69,
                    StudentID = 75,
                    Date = new DateOnly(2025, 8, 25),
                    Surah = "الأنعام",
                    FromNumber = 177,
                    ToNumber = 181,
                    StudentGrade = 72,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 70,
                    StudentID = 80,
                    Date = new DateOnly(2025, 8, 24),
                    Surah = "آل عمران",
                    FromNumber = 32,
                    ToNumber = 33,
                    StudentGrade = 78,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 71,
                    StudentID = 1,
                    Date = new DateOnly(2025, 8, 23),
                    Surah = "الفاتحة",
                    FromNumber = 75,
                    ToNumber = 79,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 72,
                    StudentID = 62,
                    Date = new DateOnly(2025, 8, 22),
                    Surah = "الأعراف",
                    FromNumber = 84,
                    ToNumber = 88,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 73,
                    StudentID = 9,
                    Date = new DateOnly(2025, 8, 21),
                    Surah = "الفاتحة",
                    FromNumber = 45,
                    ToNumber = 47,
                    StudentGrade = 98,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 74,
                    StudentID = 66,
                    Date = new DateOnly(2025, 8, 20),
                    Surah = "المائدة",
                    FromNumber = 22,
                    ToNumber = 24,
                    StudentGrade = 87,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 75,
                    StudentID = 59,
                    Date = new DateOnly(2025, 8, 19),
                    Surah = "النساء",
                    FromNumber = 175,
                    ToNumber = 178,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 76,
                    StudentID = 44,
                    Date = new DateOnly(2025, 8, 18),
                    Surah = "التوبة",
                    FromNumber = 184,
                    ToNumber = 187,
                    StudentGrade = 90,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 77,
                    StudentID = 83,
                    Date = new DateOnly(2025, 8, 17),
                    Surah = "التوبة",
                    FromNumber = 1,
                    ToNumber = 2,
                    StudentGrade = 79,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 78,
                    StudentID = 71,
                    Date = new DateOnly(2025, 8, 16),
                    Surah = "النساء",
                    FromNumber = 21,
                    ToNumber = 26,
                    StudentGrade = 83,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 79,
                    StudentID = 44,
                    Date = new DateOnly(2025, 8, 15),
                    Surah = "المائدة",
                    FromNumber = 46,
                    ToNumber = 51,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 80,
                    StudentID = 14,
                    Date = new DateOnly(2025, 8, 14),
                    Surah = "المائدة",
                    FromNumber = 14,
                    ToNumber = 19,
                    StudentGrade = 83,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 81,
                    StudentID = 43,
                    Date = new DateOnly(2025, 8, 13),
                    Surah = "المائدة",
                    FromNumber = 120,
                    ToNumber = 124,
                    StudentGrade = 76,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 82,
                    StudentID = 37,
                    Date = new DateOnly(2025, 8, 12),
                    Surah = "آل عمران",
                    FromNumber = 10,
                    ToNumber = 14,
                    StudentGrade = 72,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 83,
                    StudentID = 66,
                    Date = new DateOnly(2025, 8, 11),
                    Surah = "البقرة",
                    FromNumber = 164,
                    ToNumber = 167,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 84,
                    StudentID = 96,
                    Date = new DateOnly(2025, 8, 10),
                    Surah = "الفاتحة",
                    FromNumber = 189,
                    ToNumber = 190,
                    StudentGrade = 87,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 85,
                    StudentID = 77,
                    Date = new DateOnly(2025, 8, 9),
                    Surah = "الأنعام",
                    FromNumber = 103,
                    ToNumber = 108,
                    StudentGrade = 92,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 86,
                    StudentID = 12,
                    Date = new DateOnly(2025, 8, 8),
                    Surah = "النساء",
                    FromNumber = 196,
                    ToNumber = 197,
                    StudentGrade = 85,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 87,
                    StudentID = 52,
                    Date = new DateOnly(2025, 8, 7),
                    Surah = "التوبة",
                    FromNumber = 116,
                    ToNumber = 120,
                    StudentGrade = 94,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 88,
                    StudentID = 16,
                    Date = new DateOnly(2025, 8, 6),
                    Surah = "الأنعام",
                    FromNumber = 107,
                    ToNumber = 108,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 89,
                    StudentID = 52,
                    Date = new DateOnly(2025, 8, 5),
                    Surah = "الفاتحة",
                    FromNumber = 171,
                    ToNumber = 172,
                    StudentGrade = 79,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 90,
                    StudentID = 56,
                    Date = new DateOnly(2025, 8, 4),
                    Surah = "الأنفال",
                    FromNumber = 170,
                    ToNumber = 173,
                    StudentGrade = 77,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 91,
                    StudentID = 16,
                    Date = new DateOnly(2025, 8, 3),
                    Surah = "البقرة",
                    FromNumber = 78,
                    ToNumber = 81,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 92,
                    StudentID = 33,
                    Date = new DateOnly(2025, 8, 2),
                    Surah = "البقرة",
                    FromNumber = 25,
                    ToNumber = 29,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 93,
                    StudentID = 23,
                    Date = new DateOnly(2025, 8, 1),
                    Surah = "الفاتحة",
                    FromNumber = 113,
                    ToNumber = 117,
                    StudentGrade = 70,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 94,
                    StudentID = 85,
                    Date = new DateOnly(2025, 7, 31),
                    Surah = "المائدة",
                    FromNumber = 115,
                    ToNumber = 117,
                    StudentGrade = 77,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 95,
                    StudentID = 42,
                    Date = new DateOnly(2025, 7, 30),
                    Surah = "آل عمران",
                    FromNumber = 14,
                    ToNumber = 17,
                    StudentGrade = 92,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 96,
                    StudentID = 71,
                    Date = new DateOnly(2025, 7, 29),
                    Surah = "الأنفال",
                    FromNumber = 31,
                    ToNumber = 36,
                    StudentGrade = 75,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 97,
                    StudentID = 84,
                    Date = new DateOnly(2025, 7, 28),
                    Surah = "البقرة",
                    FromNumber = 158,
                    ToNumber = 161,
                    StudentGrade = 84,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 98,
                    StudentID = 34,
                    Date = new DateOnly(2025, 7, 27),
                    Surah = "آل عمران",
                    FromNumber = 67,
                    ToNumber = 69,
                    StudentGrade = 95,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 99,
                    StudentID = 15,
                    Date = new DateOnly(2025, 7, 26),
                    Surah = "الفاتحة",
                    FromNumber = 166,
                    ToNumber = 167,
                    StudentGrade = 84,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 100,
                    StudentID = 57,
                    Date = new DateOnly(2025, 7, 25),
                    Surah = "التوبة",
                    FromNumber = 113,
                    ToNumber = 117,
                    StudentGrade = 86,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 101,
                    StudentID = 71,
                    Date = new DateOnly(2025, 7, 24),
                    Surah = "التوبة",
                    FromNumber = 167,
                    ToNumber = 172,
                    StudentGrade = 80,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 102,
                    StudentID = 7,
                    Date = new DateOnly(2025, 7, 23),
                    Surah = "الأعراف",
                    FromNumber = 87,
                    ToNumber = 91,
                    StudentGrade = 90,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 103,
                    StudentID = 24,
                    Date = new DateOnly(2025, 7, 22),
                    Surah = "الأنفال",
                    FromNumber = 73,
                    ToNumber = 75,
                    StudentGrade = 80,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 104,
                    StudentID = 61,
                    Date = new DateOnly(2025, 7, 21),
                    Surah = "الأنعام",
                    FromNumber = 68,
                    ToNumber = 72,
                    StudentGrade = 81,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 105,
                    StudentID = 97,
                    Date = new DateOnly(2025, 7, 20),
                    Surah = "البقرة",
                    FromNumber = 39,
                    ToNumber = 41,
                    StudentGrade = 71,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 106,
                    StudentID = 3,
                    Date = new DateOnly(2025, 7, 19),
                    Surah = "المائدة",
                    FromNumber = 177,
                    ToNumber = 179,
                    StudentGrade = 70,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 107,
                    StudentID = 68,
                    Date = new DateOnly(2025, 7, 18),
                    Surah = "الأعراف",
                    FromNumber = 198,
                    ToNumber = 200,
                    StudentGrade = 77,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 108,
                    StudentID = 93,
                    Date = new DateOnly(2025, 7, 17),
                    Surah = "البقرة",
                    FromNumber = 73,
                    ToNumber = 74,
                    StudentGrade = 91,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 109,
                    StudentID = 58,
                    Date = new DateOnly(2025, 7, 16),
                    Surah = "الأنعام",
                    FromNumber = 1,
                    ToNumber = 4,
                    StudentGrade = 83,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 110,
                    StudentID = 60,
                    Date = new DateOnly(2025, 7, 15),
                    Surah = "الفاتحة",
                    FromNumber = 30,
                    ToNumber = 32,
                    StudentGrade = 79,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 111,
                    StudentID = 20,
                    Date = new DateOnly(2025, 7, 14),
                    Surah = "الأنفال",
                    FromNumber = 71,
                    ToNumber = 72,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 112,
                    StudentID = 2,
                    Date = new DateOnly(2025, 7, 13),
                    Surah = "آل عمران",
                    FromNumber = 5,
                    ToNumber = 10,
                    StudentGrade = 78,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 113,
                    StudentID = 3,
                    Date = new DateOnly(2025, 7, 12),
                    Surah = "الأنعام",
                    FromNumber = 58,
                    ToNumber = 63,
                    StudentGrade = 94,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 114,
                    StudentID = 81,
                    Date = new DateOnly(2025, 7, 11),
                    Surah = "الفاتحة",
                    FromNumber = 103,
                    ToNumber = 104,
                    StudentGrade = 95,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 115,
                    StudentID = 77,
                    Date = new DateOnly(2025, 7, 10),
                    Surah = "المائدة",
                    FromNumber = 170,
                    ToNumber = 173,
                    StudentGrade = 78,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 116,
                    StudentID = 5,
                    Date = new DateOnly(2025, 7, 9),
                    Surah = "الأنعام",
                    FromNumber = 111,
                    ToNumber = 112,
                    StudentGrade = 73,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 117,
                    StudentID = 54,
                    Date = new DateOnly(2025, 7, 8),
                    Surah = "الأنفال",
                    FromNumber = 17,
                    ToNumber = 21,
                    StudentGrade = 84,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 118,
                    StudentID = 36,
                    Date = new DateOnly(2025, 7, 7),
                    Surah = "النساء",
                    FromNumber = 191,
                    ToNumber = 195,
                    StudentGrade = 85,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 119,
                    StudentID = 78,
                    Date = new DateOnly(2025, 7, 6),
                    Surah = "الأعراف",
                    FromNumber = 55,
                    ToNumber = 56,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 120,
                    StudentID = 74,
                    Date = new DateOnly(2025, 7, 5),
                    Surah = "الفاتحة",
                    FromNumber = 54,
                    ToNumber = 55,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 121,
                    StudentID = 8,
                    Date = new DateOnly(2025, 7, 4),
                    Surah = "الأعراف",
                    FromNumber = 92,
                    ToNumber = 94,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 122,
                    StudentID = 71,
                    Date = new DateOnly(2025, 7, 3),
                    Surah = "الأنفال",
                    FromNumber = 175,
                    ToNumber = 177,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 123,
                    StudentID = 90,
                    Date = new DateOnly(2025, 7, 2),
                    Surah = "الأنعام",
                    FromNumber = 116,
                    ToNumber = 120,
                    StudentGrade = 85,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 124,
                    StudentID = 25,
                    Date = new DateOnly(2025, 7, 1),
                    Surah = "المائدة",
                    FromNumber = 86,
                    ToNumber = 89,
                    StudentGrade = 80,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 125,
                    StudentID = 31,
                    Date = new DateOnly(2025, 6, 30),
                    Surah = "البقرة",
                    FromNumber = 184,
                    ToNumber = 189,
                    StudentGrade = 76,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 126,
                    StudentID = 1,
                    Date = new DateOnly(2025, 6, 29),
                    Surah = "آل عمران",
                    FromNumber = 113,
                    ToNumber = 117,
                    StudentGrade = 80,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 127,
                    StudentID = 10,
                    Date = new DateOnly(2025, 6, 28),
                    Surah = "التوبة",
                    FromNumber = 171,
                    ToNumber = 173,
                    StudentGrade = 77,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 128,
                    StudentID = 36,
                    Date = new DateOnly(2025, 6, 27),
                    Surah = "الأنفال",
                    FromNumber = 185,
                    ToNumber = 186,
                    StudentGrade = 93,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 129,
                    StudentID = 87,
                    Date = new DateOnly(2025, 6, 26),
                    Surah = "الأعراف",
                    FromNumber = 29,
                    ToNumber = 32,
                    StudentGrade = 71,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 130,
                    StudentID = 30,
                    Date = new DateOnly(2025, 6, 25),
                    Surah = "الأعراف",
                    FromNumber = 183,
                    ToNumber = 184,
                    StudentGrade = 80,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 131,
                    StudentID = 11,
                    Date = new DateOnly(2025, 6, 24),
                    Surah = "المائدة",
                    FromNumber = 81,
                    ToNumber = 84,
                    StudentGrade = 99,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 132,
                    StudentID = 40,
                    Date = new DateOnly(2025, 6, 23),
                    Surah = "النساء",
                    FromNumber = 14,
                    ToNumber = 15,
                    StudentGrade = 85,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 133,
                    StudentID = 40,
                    Date = new DateOnly(2025, 6, 22),
                    Surah = "الأنعام",
                    FromNumber = 119,
                    ToNumber = 124,
                    StudentGrade = 98,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 134,
                    StudentID = 93,
                    Date = new DateOnly(2025, 6, 21),
                    Surah = "الأعراف",
                    FromNumber = 165,
                    ToNumber = 166,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 135,
                    StudentID = 92,
                    Date = new DateOnly(2025, 6, 20),
                    Surah = "الأنعام",
                    FromNumber = 12,
                    ToNumber = 16,
                    StudentGrade = 89,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 136,
                    StudentID = 87,
                    Date = new DateOnly(2025, 6, 19),
                    Surah = "الفاتحة",
                    FromNumber = 189,
                    ToNumber = 192,
                    StudentGrade = 70,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 137,
                    StudentID = 98,
                    Date = new DateOnly(2025, 6, 18),
                    Surah = "الأنعام",
                    FromNumber = 91,
                    ToNumber = 95,
                    StudentGrade = 91,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 138,
                    StudentID = 74,
                    Date = new DateOnly(2025, 6, 17),
                    Surah = "النساء",
                    FromNumber = 189,
                    ToNumber = 191,
                    StudentGrade = 83,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 139,
                    StudentID = 7,
                    Date = new DateOnly(2025, 6, 16),
                    Surah = "الأعراف",
                    FromNumber = 102,
                    ToNumber = 104,
                    StudentGrade = 82,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 140,
                    StudentID = 25,
                    Date = new DateOnly(2025, 6, 15),
                    Surah = "آل عمران",
                    FromNumber = 124,
                    ToNumber = 128,
                    StudentGrade = 78,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 141,
                    StudentID = 93,
                    Date = new DateOnly(2025, 6, 14),
                    Surah = "البقرة",
                    FromNumber = 106,
                    ToNumber = 108,
                    StudentGrade = 98,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 142,
                    StudentID = 8,
                    Date = new DateOnly(2025, 6, 13),
                    Surah = "آل عمران",
                    FromNumber = 51,
                    ToNumber = 55,
                    StudentGrade = 98,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 143,
                    StudentID = 20,
                    Date = new DateOnly(2025, 6, 12),
                    Surah = "آل عمران",
                    FromNumber = 151,
                    ToNumber = 155,
                    StudentGrade = 85,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 144,
                    StudentID = 27,
                    Date = new DateOnly(2025, 6, 11),
                    Surah = "النساء",
                    FromNumber = 94,
                    ToNumber = 98,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 145,
                    StudentID = 93,
                    Date = new DateOnly(2025, 6, 10),
                    Surah = "المائدة",
                    FromNumber = 166,
                    ToNumber = 168,
                    StudentGrade = 100,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 146,
                    StudentID = 80,
                    Date = new DateOnly(2025, 6, 9),
                    Surah = "الأنعام",
                    FromNumber = 38,
                    ToNumber = 41,
                    StudentGrade = 88,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 147,
                    StudentID = 5,
                    Date = new DateOnly(2025, 6, 8),
                    Surah = "التوبة",
                    FromNumber = 160,
                    ToNumber = 165,
                    StudentGrade = 85,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 148,
                    StudentID = 53,
                    Date = new DateOnly(2025, 6, 7),
                    Surah = "النساء",
                    FromNumber = 177,
                    ToNumber = 179,
                    StudentGrade = 80,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 149,
                    StudentID = 29,
                    Date = new DateOnly(2025, 6, 6),
                    Surah = "التوبة",
                    FromNumber = 115,
                    ToNumber = 118,
                    StudentGrade = 78,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 150,
                    StudentID = 94,
                    Date = new DateOnly(2025, 6, 5),
                    Surah = "الفاتحة",
                    FromNumber = 179,
                    ToNumber = 181,
                    StudentGrade = 78,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 151,
                    StudentID = 27,
                    Date = new DateOnly(2025, 6, 4),
                    Surah = "الأعراف",
                    FromNumber = 116,
                    ToNumber = 120,
                    StudentGrade = 75,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 152,
                    StudentID = 72,
                    Date = new DateOnly(2025, 6, 3),
                    Surah = "النساء",
                    FromNumber = 41,
                    ToNumber = 46,
                    StudentGrade = 85,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 153,
                    StudentID = 23,
                    Date = new DateOnly(2025, 6, 2),
                    Surah = "البقرة",
                    FromNumber = 109,
                    ToNumber = 112,
                    StudentGrade = 85,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 154,
                    StudentID = 91,
                    Date = new DateOnly(2025, 6, 1),
                    Surah = "المائدة",
                    FromNumber = 97,
                    ToNumber = 101,
                    StudentGrade = 73,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 155,
                    StudentID = 19,
                    Date = new DateOnly(2025, 5, 31),
                    Surah = "الأنعام",
                    FromNumber = 85,
                    ToNumber = 90,
                    StudentGrade = 97,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 156,
                    StudentID = 72,
                    Date = new DateOnly(2025, 5, 30),
                    Surah = "الفاتحة",
                    FromNumber = 72,
                    ToNumber = 76,
                    StudentGrade = 100,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 157,
                    StudentID = 73,
                    Date = new DateOnly(2025, 5, 29),
                    Surah = "الفاتحة",
                    FromNumber = 86,
                    ToNumber = 88,
                    StudentGrade = 84,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 158,
                    StudentID = 26,
                    Date = new DateOnly(2025, 5, 28),
                    Surah = "الأنفال",
                    FromNumber = 93,
                    ToNumber = 97,
                    StudentGrade = 89,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 159,
                    StudentID = 56,
                    Date = new DateOnly(2025, 5, 27),
                    Surah = "المائدة",
                    FromNumber = 79,
                    ToNumber = 81,
                    StudentGrade = 98,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 160,
                    StudentID = 48,
                    Date = new DateOnly(2025, 5, 26),
                    Surah = "الأعراف",
                    FromNumber = 62,
                    ToNumber = 66,
                    StudentGrade = 85,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 161,
                    StudentID = 21,
                    Date = new DateOnly(2025, 5, 25),
                    Surah = "النساء",
                    FromNumber = 75,
                    ToNumber = 80,
                    StudentGrade = 88,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 162,
                    StudentID = 8,
                    Date = new DateOnly(2025, 5, 24),
                    Surah = "الأنفال",
                    FromNumber = 134,
                    ToNumber = 139,
                    StudentGrade = 77,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 163,
                    StudentID = 83,
                    Date = new DateOnly(2025, 5, 23),
                    Surah = "الأنعام",
                    FromNumber = 180,
                    ToNumber = 183,
                    StudentGrade = 97,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 164,
                    StudentID = 94,
                    Date = new DateOnly(2025, 5, 22),
                    Surah = "التوبة",
                    FromNumber = 179,
                    ToNumber = 180,
                    StudentGrade = 89,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 165,
                    StudentID = 56,
                    Date = new DateOnly(2025, 5, 21),
                    Surah = "البقرة",
                    FromNumber = 26,
                    ToNumber = 31,
                    StudentGrade = 75,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 166,
                    StudentID = 99,
                    Date = new DateOnly(2025, 5, 20),
                    Surah = "الفاتحة",
                    FromNumber = 145,
                    ToNumber = 148,
                    StudentGrade = 85,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 167,
                    StudentID = 95,
                    Date = new DateOnly(2025, 5, 19),
                    Surah = "آل عمران",
                    FromNumber = 145,
                    ToNumber = 146,
                    StudentGrade = 76,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 168,
                    StudentID = 26,
                    Date = new DateOnly(2025, 5, 18),
                    Surah = "البقرة",
                    FromNumber = 48,
                    ToNumber = 50,
                    StudentGrade = 73,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 169,
                    StudentID = 96,
                    Date = new DateOnly(2025, 5, 17),
                    Surah = "آل عمران",
                    FromNumber = 104,
                    ToNumber = 108,
                    StudentGrade = 79,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 170,
                    StudentID = 99,
                    Date = new DateOnly(2025, 5, 16),
                    Surah = "المائدة",
                    FromNumber = 28,
                    ToNumber = 30,
                    StudentGrade = 72,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 171,
                    StudentID = 24,
                    Date = new DateOnly(2025, 5, 15),
                    Surah = "النساء",
                    FromNumber = 23,
                    ToNumber = 26,
                    StudentGrade = 88,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 172,
                    StudentID = 35,
                    Date = new DateOnly(2025, 5, 14),
                    Surah = "الفاتحة",
                    FromNumber = 72,
                    ToNumber = 73,
                    StudentGrade = 83,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 173,
                    StudentID = 26,
                    Date = new DateOnly(2025, 5, 13),
                    Surah = "آل عمران",
                    FromNumber = 1,
                    ToNumber = 6,
                    StudentGrade = 90,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 174,
                    StudentID = 48,
                    Date = new DateOnly(2025, 5, 12),
                    Surah = "الفاتحة",
                    FromNumber = 196,
                    ToNumber = 201,
                    StudentGrade = 87,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 175,
                    StudentID = 25,
                    Date = new DateOnly(2025, 5, 11),
                    Surah = "الأنعام",
                    FromNumber = 62,
                    ToNumber = 65,
                    StudentGrade = 86,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 176,
                    StudentID = 27,
                    Date = new DateOnly(2025, 5, 10),
                    Surah = "المائدة",
                    FromNumber = 127,
                    ToNumber = 132,
                    StudentGrade = 74,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 177,
                    StudentID = 90,
                    Date = new DateOnly(2025, 5, 9),
                    Surah = "النساء",
                    FromNumber = 66,
                    ToNumber = 69,
                    StudentGrade = 87,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 178,
                    StudentID = 15,
                    Date = new DateOnly(2025, 5, 8),
                    Surah = "الأنعام",
                    FromNumber = 103,
                    ToNumber = 104,
                    StudentGrade = 86,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 179,
                    StudentID = 40,
                    Date = new DateOnly(2025, 5, 7),
                    Surah = "البقرة",
                    FromNumber = 175,
                    ToNumber = 180,
                    StudentGrade = 91,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 180,
                    StudentID = 28,
                    Date = new DateOnly(2025, 5, 6),
                    Surah = "آل عمران",
                    FromNumber = 190,
                    ToNumber = 194,
                    StudentGrade = 93,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 181,
                    StudentID = 78,
                    Date = new DateOnly(2025, 5, 5),
                    Surah = "النساء",
                    FromNumber = 160,
                    ToNumber = 162,
                    StudentGrade = 89,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 182,
                    StudentID = 20,
                    Date = new DateOnly(2025, 5, 4),
                    Surah = "الأنعام",
                    FromNumber = 123,
                    ToNumber = 125,
                    StudentGrade = 75,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 183,
                    StudentID = 99,
                    Date = new DateOnly(2025, 5, 3),
                    Surah = "الفاتحة",
                    FromNumber = 150,
                    ToNumber = 155,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 184,
                    StudentID = 78,
                    Date = new DateOnly(2025, 5, 2),
                    Surah = "آل عمران",
                    FromNumber = 63,
                    ToNumber = 68,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 185,
                    StudentID = 65,
                    Date = new DateOnly(2025, 5, 1),
                    Surah = "الأعراف",
                    FromNumber = 88,
                    ToNumber = 92,
                    StudentGrade = 97,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 186,
                    StudentID = 1,
                    Date = new DateOnly(2025, 4, 30),
                    Surah = "البقرة",
                    FromNumber = 69,
                    ToNumber = 73,
                    StudentGrade = 100,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 187,
                    StudentID = 39,
                    Date = new DateOnly(2025, 4, 29),
                    Surah = "الفاتحة",
                    FromNumber = 48,
                    ToNumber = 51,
                    StudentGrade = 96,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 188,
                    StudentID = 88,
                    Date = new DateOnly(2025, 4, 28),
                    Surah = "المائدة",
                    FromNumber = 169,
                    ToNumber = 170,
                    StudentGrade = 84,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 189,
                    StudentID = 98,
                    Date = new DateOnly(2025, 4, 27),
                    Surah = "آل عمران",
                    FromNumber = 159,
                    ToNumber = 160,
                    StudentGrade = 86,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 190,
                    StudentID = 17,
                    Date = new DateOnly(2025, 4, 26),
                    Surah = "البقرة",
                    FromNumber = 140,
                    ToNumber = 145,
                    StudentGrade = 77,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 191,
                    StudentID = 8,
                    Date = new DateOnly(2025, 4, 25),
                    Surah = "البقرة",
                    FromNumber = 53,
                    ToNumber = 55,
                    StudentGrade = 82,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 192,
                    StudentID = 18,
                    Date = new DateOnly(2025, 4, 24),
                    Surah = "آل عمران",
                    FromNumber = 76,
                    ToNumber = 81,
                    StudentGrade = 71,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 193,
                    StudentID = 37,
                    Date = new DateOnly(2025, 4, 23),
                    Surah = "آل عمران",
                    FromNumber = 147,
                    ToNumber = 150,
                    StudentGrade = 96,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 194,
                    StudentID = 100,
                    Date = new DateOnly(2025, 4, 22),
                    Surah = "المائدة",
                    FromNumber = 4,
                    ToNumber = 9,
                    StudentGrade = 83,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 195,
                    StudentID = 72,
                    Date = new DateOnly(2025, 4, 21),
                    Surah = "المائدة",
                    FromNumber = 167,
                    ToNumber = 172,
                    StudentGrade = 84,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 196,
                    StudentID = 96,
                    Date = new DateOnly(2025, 4, 20),
                    Surah = "المائدة",
                    FromNumber = 181,
                    ToNumber = 182,
                    StudentGrade = 94,
                    Appreciation = "جيد"
                },
                new DailyReview
                {
                    Id = 197,
                    StudentID = 60,
                    Date = new DateOnly(2025, 4, 19),
                    Surah = "الأنعام",
                    FromNumber = 80,
                    ToNumber = 83,
                    StudentGrade = 87,
                    Appreciation = "مقبول"
                },
                new DailyReview
                {
                    Id = 198,
                    StudentID = 45,
                    Date = new DateOnly(2025, 4, 18),
                    Surah = "آل عمران",
                    FromNumber = 156,
                    ToNumber = 158,
                    StudentGrade = 70,
                    Appreciation = "جيد جدًا"
                },
                new DailyReview
                {
                    Id = 199,
                    StudentID = 10,
                    Date = new DateOnly(2025, 4, 17),
                    Surah = "المائدة",
                    FromNumber = 199,
                    ToNumber = 200,
                    StudentGrade = 97,
                    Appreciation = "ممتاز"
                },
                new DailyReview
                {
                    Id = 200,
                    StudentID = 23,
                    Date = new DateOnly(2025, 4, 16),
                    Surah = "المائدة",
                    FromNumber = 157,
                    ToNumber = 161,
                    StudentGrade = 81,
                    Appreciation = "جيد جدًا"
                }
            );
        }
    }
}
