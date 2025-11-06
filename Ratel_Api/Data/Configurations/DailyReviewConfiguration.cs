using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;
using System;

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
                        StudentID = 16,
                        Date = new DateOnly(2025, 11, 01),
                        FromSurah = "الأعلى",
                        ToSurah = "الأعلى",
                        FromNumber = 16,
                        ToNumber = 18,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 19,
                        FinalScore = 81
                    },
                    new DailyReview
                    {
                        Id = 2,
                        StudentID = 26,
                        Date = new DateOnly(2025, 10, 31),
                        FromSurah = "الطور",
                        ToSurah = "البروج",
                        FromNumber = 5,
                        ToNumber = 14,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 35,
                        FinalScore = 65
                    },
                    new DailyReview
                    {
                        Id = 3,
                        StudentID = 69,
                        Date = new DateOnly(2025, 10, 30),
                        FromSurah = "الجن",
                        ToSurah = "الجن",
                        FromNumber = 1,
                        ToNumber = 1,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 4,
                        FinalScore = 96
                    },
                    new DailyReview
                    {
                        Id = 4,
                        StudentID = 46,
                        Date = new DateOnly(2025, 10, 29),
                        FromSurah = "الليل",
                        ToSurah = "الليل",
                        FromNumber = 10,
                        ToNumber = 17,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 5,
                        StudentID = 63,
                        Date = new DateOnly(2025, 10, 28),
                        FromSurah = "العنكبوت",
                        ToSurah = "فاطر",
                        FromNumber = 7,
                        ToNumber = 42,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 40,
                        FinalScore = 60
                    },
                    new DailyReview
                    {
                        Id = 6,
                        StudentID = 1,
                        Date = new DateOnly(2025, 10, 27),
                        FromSurah = "النبأ",
                        ToSurah = "التكوير",
                        FromNumber = 4,
                        ToNumber = 28,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 9,
                        FinalScore = 91
                    },
                    new DailyReview
                    {
                        Id = 7,
                        StudentID = 67,
                        Date = new DateOnly(2025, 10, 26),
                        FromSurah = "الحجرات",
                        ToSurah = "الحجرات",
                        FromNumber = 7,
                        ToNumber = 17,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 31,
                        FinalScore = 69
                    },
                    new DailyReview
                    {
                        Id = 8,
                        StudentID = 82,
                        Date = new DateOnly(2025, 10, 25),
                        FromSurah = "النحل",
                        ToSurah = "النحل",
                        FromNumber = 45,
                        ToNumber = 61,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 2,
                        FinalScore = 98
                    },
                    new DailyReview
                    {
                        Id = 9,
                        StudentID = 46,
                        Date = new DateOnly(2025, 10, 24),
                        FromSurah = "فصلت",
                        ToSurah = "فصلت",
                        FromNumber = 48,
                        ToNumber = 48,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 27,
                        FinalScore = 73
                    },
                    new DailyReview
                    {
                        Id = 10,
                        StudentID = 71,
                        Date = new DateOnly(2025, 10, 23),
                        FromSurah = "المائدة",
                        ToSurah = "المائدة",
                        FromNumber = 39,
                        ToNumber = 96,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 10,
                        FinalScore = 90
                    },
                    new DailyReview
                    {
                        Id = 11,
                        StudentID = 95,
                        Date = new DateOnly(2025, 10, 22),
                        FromSurah = "مريم",
                        ToSurah = "الناس",
                        FromNumber = 5,
                        ToNumber = 5,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 12,
                        StudentID = 94,
                        Date = new DateOnly(2025, 10, 21),
                        FromSurah = "يونس",
                        ToSurah = "يونس",
                        FromNumber = 97,
                        ToNumber = 103,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 40,
                        FinalScore = 60
                    },
                    new DailyReview
                    {
                        Id = 13,
                        StudentID = 1,
                        Date = new DateOnly(2025, 10, 20),
                        FromSurah = "الإخلاص",
                        ToSurah = "الإخلاص",
                        FromNumber = 1,
                        ToNumber = 2,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 27,
                        FinalScore = 73
                    },
                    new DailyReview
                    {
                        Id = 14,
                        StudentID = 8,
                        Date = new DateOnly(2025, 10, 19),
                        FromSurah = "الحج",
                        ToSurah = "الحج",
                        FromNumber = 35,
                        ToNumber = 63,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 15,
                        StudentID = 99,
                        Date = new DateOnly(2025, 10, 18),
                        FromSurah = "السجدة",
                        ToSurah = "السجدة",
                        FromNumber = 7,
                        ToNumber = 18,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 33,
                        FinalScore = 67
                    },
                    new DailyReview
                    {
                        Id = 16,
                        StudentID = 3,
                        Date = new DateOnly(2025, 10, 17),
                        FromSurah = "البقرة",
                        ToSurah = "الحجرات",
                        FromNumber = 5,
                        ToNumber = 3,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 17,
                        StudentID = 53,
                        Date = new DateOnly(2025, 10, 16),
                        FromSurah = "الحديد",
                        ToSurah = "الشرح",
                        FromNumber = 7,
                        ToNumber = 6,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 17,
                        FinalScore = 83
                    },
                    new DailyReview
                    {
                        Id = 18,
                        StudentID = 38,
                        Date = new DateOnly(2025, 10, 15),
                        FromSurah = "سبأ",
                        ToSurah = "الكافرون",
                        FromNumber = 6,
                        ToNumber = 6,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 8,
                        FinalScore = 92
                    },
                    new DailyReview
                    {
                        Id = 19,
                        StudentID = 46,
                        Date = new DateOnly(2025, 10, 14),
                        FromSurah = "الفيل",
                        ToSurah = "الناس",
                        FromNumber = 3,
                        ToNumber = 1,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 0,
                        FinalScore = 100
                    },
                    new DailyReview
                    {
                        Id = 20,
                        StudentID = 25,
                        Date = new DateOnly(2025, 10, 13),
                        FromSurah = "الرعد",
                        ToSurah = "الدخان",
                        FromNumber = 6,
                        ToNumber = 34,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    },
                    new DailyReview
                    {
                        Id = 21,
                        StudentID = 43,
                        Date = new DateOnly(2025, 10, 12),
                        FromSurah = "التين",
                        ToSurah = "الكافرون",
                        FromNumber = 5,
                        ToNumber = 2,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 22,
                        StudentID = 71,
                        Date = new DateOnly(2025, 10, 11),
                        FromSurah = "سبأ",
                        ToSurah = "سبأ",
                        FromNumber = 6,
                        ToNumber = 52,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 33,
                        FinalScore = 67
                    },
                    new DailyReview
                    {
                        Id = 23,
                        StudentID = 28,
                        Date = new DateOnly(2025, 10, 10),
                        FromSurah = "المدثر",
                        ToSurah = "المرسلات",
                        FromNumber = 8,
                        ToNumber = 21,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 4,
                        FinalScore = 96
                    },
                    new DailyReview
                    {
                        Id = 24,
                        StudentID = 86,
                        Date = new DateOnly(2025, 10, 09),
                        FromSurah = "العلق",
                        ToSurah = "العلق",
                        FromNumber = 3,
                        ToNumber = 10,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 9,
                        FinalScore = 91
                    },
                    new DailyReview
                    {
                        Id = 25,
                        StudentID = 18,
                        Date = new DateOnly(2025, 10, 08),
                        FromSurah = "البروج",
                        ToSurah = "البلد",
                        FromNumber = 10,
                        ToNumber = 9,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 26,
                        StudentID = 54,
                        Date = new DateOnly(2025, 10, 07),
                        FromSurah = "الروم",
                        ToSurah = "الماعون",
                        FromNumber = 3,
                        ToNumber = 4,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 5,
                        FinalScore = 95
                    },
                    new DailyReview
                    {
                        Id = 27,
                        StudentID = 47,
                        Date = new DateOnly(2025, 10, 06),
                        FromSurah = "الأنعام",
                        ToSurah = "المزمل",
                        FromNumber = 4,
                        ToNumber = 10,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 28,
                        StudentID = 94,
                        Date = new DateOnly(2025, 10, 05),
                        FromSurah = "الماعون",
                        ToSurah = "الكافرون",
                        FromNumber = 6,
                        ToNumber = 4,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 2,
                        FinalScore = 98
                    },
                    new DailyReview
                    {
                        Id = 29,
                        StudentID = 50,
                        Date = new DateOnly(2025, 10, 04),
                        FromSurah = "الغاشية",
                        ToSurah = "الغاشية",
                        FromNumber = 14,
                        ToNumber = 14,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 8,
                        FinalScore = 92
                    },
                    new DailyReview
                    {
                        Id = 30,
                        StudentID = 26,
                        Date = new DateOnly(2025, 10, 03),
                        FromSurah = "الشورى",
                        ToSurah = "الشورى",
                        FromNumber = 37,
                        ToNumber = 42,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 21,
                        FinalScore = 79
                    },
                    new DailyReview
                    {
                        Id = 31,
                        StudentID = 66,
                        Date = new DateOnly(2025, 10, 02),
                        FromSurah = "البلد",
                        ToSurah = "البلد",
                        FromNumber = 17,
                        ToNumber = 18,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 31,
                        FinalScore = 69
                    },
                    new DailyReview
                    {
                        Id = 32,
                        StudentID = 62,
                        Date = new DateOnly(2025, 10, 01),
                        FromSurah = "الطارق",
                        ToSurah = "الطارق",
                        FromNumber = 7,
                        ToNumber = 16,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 3,
                        FinalScore = 97
                    },
                    new DailyReview
                    {
                        Id = 33,
                        StudentID = 2,
                        Date = new DateOnly(2025, 09, 30),
                        FromSurah = "يس",
                        ToSurah = "يس",
                        FromNumber = 23,
                        ToNumber = 27,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 5,
                        FinalScore = 95
                    },
                    new DailyReview
                    {
                        Id = 34,
                        StudentID = 23,
                        Date = new DateOnly(2025, 09, 29),
                        FromSurah = "ق",
                        ToSurah = "القارعة",
                        FromNumber = 1,
                        ToNumber = 11,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 35,
                        StudentID = 62,
                        Date = new DateOnly(2025, 09, 28),
                        FromSurah = "الأحقاف",
                        ToSurah = "البينة",
                        FromNumber = 5,
                        ToNumber = 8,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 30,
                        FinalScore = 70
                    },
                    new DailyReview
                    {
                        Id = 36,
                        StudentID = 21,
                        Date = new DateOnly(2025, 09, 27),
                        FromSurah = "سبأ",
                        ToSurah = "العاديات",
                        FromNumber = 7,
                        ToNumber = 11,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 37,
                        StudentID = 33,
                        Date = new DateOnly(2025, 09, 26),
                        FromSurah = "الطارق",
                        ToSurah = "الفجر",
                        FromNumber = 9,
                        ToNumber = 12,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 24,
                        FinalScore = 76
                    },
                    new DailyReview
                    {
                        Id = 38,
                        StudentID = 10,
                        Date = new DateOnly(2025, 09, 25),
                        FromSurah = "الفرقان",
                        ToSurah = "الناس",
                        FromNumber = 1,
                        ToNumber = 5,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 38,
                        FinalScore = 62
                    },
                    new DailyReview
                    {
                        Id = 39,
                        StudentID = 64,
                        Date = new DateOnly(2025, 09, 24),
                        FromSurah = "الرحمن",
                        ToSurah = "الرحمن",
                        FromNumber = 16,
                        ToNumber = 58,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 16,
                        FinalScore = 84
                    },
                    new DailyReview
                    {
                        Id = 40,
                        StudentID = 34,
                        Date = new DateOnly(2025, 09, 23),
                        FromSurah = "الكافرون",
                        ToSurah = "الناس",
                        FromNumber = 1,
                        ToNumber = 1,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 41,
                        StudentID = 20,
                        Date = new DateOnly(2025, 09, 22),
                        FromSurah = "التكاثر",
                        ToSurah = "الماعون",
                        FromNumber = 3,
                        ToNumber = 5,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 40,
                        FinalScore = 60
                    },
                    new DailyReview
                    {
                        Id = 42,
                        StudentID = 28,
                        Date = new DateOnly(2025, 09, 21),
                        FromSurah = "المطففين",
                        ToSurah = "المطففين",
                        FromNumber = 29,
                        ToNumber = 30,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 16,
                        FinalScore = 84
                    },
                    new DailyReview
                    {
                        Id = 43,
                        StudentID = 35,
                        Date = new DateOnly(2025, 09, 20),
                        FromSurah = "الإسراء",
                        ToSurah = "الإسراء",
                        FromNumber = 105,
                        ToNumber = 108,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 34,
                        FinalScore = 66
                    },
                    new DailyReview
                    {
                        Id = 44,
                        StudentID = 59,
                        Date = new DateOnly(2025, 09, 19),
                        FromSurah = "النصر",
                        ToSurah = "الفلق",
                        FromNumber = 3,
                        ToNumber = 5,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 5,
                        FinalScore = 95
                    },
                    new DailyReview
                    {
                        Id = 45,
                        StudentID = 61,
                        Date = new DateOnly(2025, 09, 18),
                        FromSurah = "البينة",
                        ToSurah = "المسد",
                        FromNumber = 2,
                        ToNumber = 2,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 17,
                        FinalScore = 83
                    },
                    new DailyReview
                    {
                        Id = 46,
                        StudentID = 49,
                        Date = new DateOnly(2025, 09, 17),
                        FromSurah = "القمر",
                        ToSurah = "البلد",
                        FromNumber = 8,
                        ToNumber = 9,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 21,
                        FinalScore = 79
                    },
                    new DailyReview
                    {
                        Id = 47,
                        StudentID = 99,
                        Date = new DateOnly(2025, 09, 16),
                        FromSurah = "التغابن",
                        ToSurah = "التغابن",
                        FromNumber = 7,
                        ToNumber = 13,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 1,
                        FinalScore = 99
                    },
                    new DailyReview
                    {
                        Id = 48,
                        StudentID = 39,
                        Date = new DateOnly(2025, 09, 15),
                        FromSurah = "البقرة",
                        ToSurah = "طه",
                        FromNumber = 3,
                        ToNumber = 135,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 49,
                        StudentID = 5,
                        Date = new DateOnly(2025, 09, 14),
                        FromSurah = "الأنعام",
                        ToSurah = "قريش",
                        FromNumber = 1,
                        ToNumber = 1,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 50,
                        StudentID = 14,
                        Date = new DateOnly(2025, 09, 13),
                        FromSurah = "الكافرون",
                        ToSurah = "النصر",
                        FromNumber = 3,
                        ToNumber = 2,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 14,
                        FinalScore = 86
                    },
                    new DailyReview
                    {
                        Id = 51,
                        StudentID = 80,
                        Date = new DateOnly(2025, 09, 12),
                        FromSurah = "الحشر",
                        ToSurah = "الممتحنة",
                        FromNumber = 1,
                        ToNumber = 13,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 26,
                        FinalScore = 74
                    },
                    new DailyReview
                    {
                        Id = 52,
                        StudentID = 58,
                        Date = new DateOnly(2025, 09, 11),
                        FromSurah = "الكافرون",
                        ToSurah = "الفلق",
                        FromNumber = 1,
                        ToNumber = 4,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 53,
                        StudentID = 30,
                        Date = new DateOnly(2025, 09, 10),
                        FromSurah = "البروج",
                        ToSurah = "البروج",
                        FromNumber = 7,
                        ToNumber = 11,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 36,
                        FinalScore = 64
                    },
                    new DailyReview
                    {
                        Id = 54,
                        StudentID = 75,
                        Date = new DateOnly(2025, 09, 09),
                        FromSurah = "القمر",
                        ToSurah = "القمر",
                        FromNumber = 35,
                        ToNumber = 40,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 30,
                        FinalScore = 70
                    },
                    new DailyReview
                    {
                        Id = 55,
                        StudentID = 17,
                        Date = new DateOnly(2025, 09, 08),
                        FromSurah = "غافر",
                        ToSurah = "غافر",
                        FromNumber = 41,
                        ToNumber = 62,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 56,
                        StudentID = 64,
                        Date = new DateOnly(2025, 09, 07),
                        FromSurah = "الجمعة",
                        ToSurah = "التغابن",
                        FromNumber = 2,
                        ToNumber = 10,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 57,
                        StudentID = 57,
                        Date = new DateOnly(2025, 09, 06),
                        FromSurah = "إبراهيم",
                        ToSurah = "إبراهيم",
                        FromNumber = 24,
                        ToNumber = 50,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 25,
                        FinalScore = 75
                    },
                    new DailyReview
                    {
                        Id = 58,
                        StudentID = 20,
                        Date = new DateOnly(2025, 09, 05),
                        FromSurah = "التحريم",
                        ToSurah = "العلق",
                        FromNumber = 8,
                        ToNumber = 13,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 29,
                        FinalScore = 71
                    },
                    new DailyReview
                    {
                        Id = 59,
                        StudentID = 94,
                        Date = new DateOnly(2025, 09, 04),
                        FromSurah = "الروم",
                        ToSurah = "النازعات",
                        FromNumber = 9,
                        ToNumber = 19,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 11,
                        FinalScore = 89
                    },
                    new DailyReview
                    {
                        Id = 60,
                        StudentID = 89,
                        Date = new DateOnly(2025, 09, 03),
                        FromSurah = "التكاثر",
                        ToSurah = "التكاثر",
                        FromNumber = 5,
                        ToNumber = 5,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 61,
                        StudentID = 10,
                        Date = new DateOnly(2025, 09, 02),
                        FromSurah = "النصر",
                        ToSurah = "الفلق",
                        FromNumber = 3,
                        ToNumber = 5,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    },
                    new DailyReview
                    {
                        Id = 62,
                        StudentID = 7,
                        Date = new DateOnly(2025, 09, 01),
                        FromSurah = "الجاثية",
                        ToSurah = "نوح",
                        FromNumber = 2,
                        ToNumber = 25,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 63,
                        StudentID = 88,
                        Date = new DateOnly(2025, 08, 31),
                        FromSurah = "النبأ",
                        ToSurah = "الفيل",
                        FromNumber = 3,
                        ToNumber = 4,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 64,
                        StudentID = 78,
                        Date = new DateOnly(2025, 08, 30),
                        FromSurah = "الرعد",
                        ToSurah = "الرعد",
                        FromNumber = 26,
                        ToNumber = 42,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 36,
                        FinalScore = 64
                    },
                    new DailyReview
                    {
                        Id = 65,
                        StudentID = 25,
                        Date = new DateOnly(2025, 08, 29),
                        FromSurah = "نوح",
                        ToSurah = "المزمل",
                        FromNumber = 10,
                        ToNumber = 19,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 3,
                        FinalScore = 97
                    },
                    new DailyReview
                    {
                        Id = 66,
                        StudentID = 37,
                        Date = new DateOnly(2025, 08, 28),
                        FromSurah = "التغابن",
                        ToSurah = "التغابن",
                        FromNumber = 3,
                        ToNumber = 18,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 67,
                        StudentID = 57,
                        Date = new DateOnly(2025, 08, 27),
                        FromSurah = "الرعد",
                        ToSurah = "الذاريات",
                        FromNumber = 10,
                        ToNumber = 54,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 36,
                        FinalScore = 64
                    },
                    new DailyReview
                    {
                        Id = 68,
                        StudentID = 82,
                        Date = new DateOnly(2025, 08, 26),
                        FromSurah = "المعارج",
                        ToSurah = "نوح",
                        FromNumber = 7,
                        ToNumber = 27,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 69,
                        StudentID = 78,
                        Date = new DateOnly(2025, 08, 25),
                        FromSurah = "المدثر",
                        ToSurah = "الطارق",
                        FromNumber = 3,
                        ToNumber = 4,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 70,
                        StudentID = 20,
                        Date = new DateOnly(2025, 08, 24),
                        FromSurah = "غافر",
                        ToSurah = "الملك",
                        FromNumber = 1,
                        ToNumber = 25,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 39,
                        FinalScore = 61
                    },
                    new DailyReview
                    {
                        Id = 71,
                        StudentID = 32,
                        Date = new DateOnly(2025, 08, 23),
                        FromSurah = "الحجرات",
                        ToSurah = "الضحى",
                        FromNumber = 6,
                        ToNumber = 7,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 10,
                        FinalScore = 90
                    },
                    new DailyReview
                    {
                        Id = 72,
                        StudentID = 62,
                        Date = new DateOnly(2025, 08, 22),
                        FromSurah = "يوسف",
                        ToSurah = "يوسف",
                        FromNumber = 60,
                        ToNumber = 86,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 73,
                        StudentID = 35,
                        Date = new DateOnly(2025, 08, 21),
                        FromSurah = "المعارج",
                        ToSurah = "الهمزة",
                        FromNumber = 2,
                        ToNumber = 8,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 74,
                        StudentID = 62,
                        Date = new DateOnly(2025, 08, 20),
                        FromSurah = "الجمعة",
                        ToSurah = "الطلاق",
                        FromNumber = 9,
                        ToNumber = 3,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 32,
                        FinalScore = 68
                    },
                    new DailyReview
                    {
                        Id = 75,
                        StudentID = 12,
                        Date = new DateOnly(2025, 08, 19),
                        FromSurah = "الفاتحة",
                        ToSurah = "الفاتحة",
                        FromNumber = 6,
                        ToNumber = 7,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 14,
                        FinalScore = 86
                    },
                    new DailyReview
                    {
                        Id = 76,
                        StudentID = 68,
                        Date = new DateOnly(2025, 08, 18),
                        FromSurah = "الأنعام",
                        ToSurah = "الأنعام",
                        FromNumber = 109,
                        ToNumber = 126,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 24,
                        FinalScore = 76
                    },
                    new DailyReview
                    {
                        Id = 77,
                        StudentID = 84,
                        Date = new DateOnly(2025, 08, 17),
                        FromSurah = "المنافقون",
                        ToSurah = "الجن",
                        FromNumber = 5,
                        ToNumber = 27,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 78,
                        StudentID = 92,
                        Date = new DateOnly(2025, 08, 16),
                        FromSurah = "الفيل",
                        ToSurah = "الفيل",
                        FromNumber = 1,
                        ToNumber = 5,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 79,
                        StudentID = 94,
                        Date = new DateOnly(2025, 08, 15),
                        FromSurah = "العاديات",
                        ToSurah = "الفيل",
                        FromNumber = 5,
                        ToNumber = 2,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 80,
                        StudentID = 62,
                        Date = new DateOnly(2025, 08, 14),
                        FromSurah = "المجادلة",
                        ToSurah = "التين",
                        FromNumber = 4,
                        ToNumber = 4,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 12,
                        FinalScore = 88
                    },
                    new DailyReview
                    {
                        Id = 81,
                        StudentID = 86,
                        Date = new DateOnly(2025, 08, 13),
                        FromSurah = "الزمر",
                        ToSurah = "الزمر",
                        FromNumber = 57,
                        ToNumber = 64,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 18,
                        FinalScore = 82
                    },
                    new DailyReview
                    {
                        Id = 82,
                        StudentID = 67,
                        Date = new DateOnly(2025, 08, 12),
                        FromSurah = "ص",
                        ToSurah = "النبأ",
                        FromNumber = 10,
                        ToNumber = 9,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    },
                    new DailyReview
                    {
                        Id = 83,
                        StudentID = 65,
                        Date = new DateOnly(2025, 08, 11),
                        FromSurah = "النساء",
                        ToSurah = "القمر",
                        FromNumber = 5,
                        ToNumber = 53,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 30,
                        FinalScore = 70
                    },
                    new DailyReview
                    {
                        Id = 84,
                        StudentID = 33,
                        Date = new DateOnly(2025, 08, 10),
                        FromSurah = "الذاريات",
                        ToSurah = "الذاريات",
                        FromNumber = 4,
                        ToNumber = 44,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 24,
                        FinalScore = 76
                    },
                    new DailyReview
                    {
                        Id = 85,
                        StudentID = 64,
                        Date = new DateOnly(2025, 08, 09),
                        FromSurah = "المجادلة",
                        ToSurah = "الطلاق",
                        FromNumber = 4,
                        ToNumber = 4,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 35,
                        FinalScore = 65
                    },
                    new DailyReview
                    {
                        Id = 86,
                        StudentID = 100,
                        Date = new DateOnly(2025, 08, 08),
                        FromSurah = "الإنشقاق",
                        ToSurah = "الضحى",
                        FromNumber = 10,
                        ToNumber = 6,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 20,
                        FinalScore = 80
                    },
                    new DailyReview
                    {
                        Id = 87,
                        StudentID = 92,
                        Date = new DateOnly(2025, 08, 07),
                        FromSurah = "القلم",
                        ToSurah = "القلم",
                        FromNumber = 4,
                        ToNumber = 19,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 26,
                        FinalScore = 74
                    },
                    new DailyReview
                    {
                        Id = 88,
                        StudentID = 25,
                        Date = new DateOnly(2025, 08, 06),
                        FromSurah = "القصص",
                        ToSurah = "الذاريات",
                        FromNumber = 8,
                        ToNumber = 28,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 89,
                        StudentID = 6,
                        Date = new DateOnly(2025, 08, 05),
                        FromSurah = "التحريم",
                        ToSurah = "التحريم",
                        FromNumber = 7,
                        ToNumber = 12,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 90,
                        StudentID = 1,
                        Date = new DateOnly(2025, 08, 04),
                        FromSurah = "السجدة",
                        ToSurah = "السجدة",
                        FromNumber = 19,
                        ToNumber = 19,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 3,
                        FinalScore = 97
                    },
                    new DailyReview
                    {
                        Id = 91,
                        StudentID = 4,
                        Date = new DateOnly(2025, 08, 03),
                        FromSurah = "القدر",
                        ToSurah = "القدر",
                        FromNumber = 4,
                        ToNumber = 5,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 16,
                        FinalScore = 84
                    },
                    new DailyReview
                    {
                        Id = 92,
                        StudentID = 2,
                        Date = new DateOnly(2025, 08, 02),
                        FromSurah = "إبراهيم",
                        ToSurah = "المزمل",
                        FromNumber = 4,
                        ToNumber = 2,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 27,
                        FinalScore = 73
                    },
                    new DailyReview
                    {
                        Id = 93,
                        StudentID = 78,
                        Date = new DateOnly(2025, 08, 01),
                        FromSurah = "الإخلاص",
                        ToSurah = "الفلق",
                        FromNumber = 1,
                        ToNumber = 3,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 19,
                        FinalScore = 81
                    },
                    new DailyReview
                    {
                        Id = 94,
                        StudentID = 41,
                        Date = new DateOnly(2025, 07, 31),
                        FromSurah = "المرسلات",
                        ToSurah = "الغاشية",
                        FromNumber = 8,
                        ToNumber = 18,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    },
                    new DailyReview
                    {
                        Id = 95,
                        StudentID = 64,
                        Date = new DateOnly(2025, 07, 30),
                        FromSurah = "القدر",
                        ToSurah = "قريش",
                        FromNumber = 3,
                        ToNumber = 2,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 96,
                        StudentID = 26,
                        Date = new DateOnly(2025, 07, 29),
                        FromSurah = "يس",
                        ToSurah = "غافر",
                        FromNumber = 5,
                        ToNumber = 51,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 17,
                        FinalScore = 83
                    },
                    new DailyReview
                    {
                        Id = 97,
                        StudentID = 46,
                        Date = new DateOnly(2025, 07, 28),
                        FromSurah = "القارعة",
                        ToSurah = "القارعة",
                        FromNumber = 9,
                        ToNumber = 10,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 17,
                        FinalScore = 83
                    },
                    new DailyReview
                    {
                        Id = 98,
                        StudentID = 88,
                        Date = new DateOnly(2025, 07, 27),
                        FromSurah = "القمر",
                        ToSurah = "المزمل",
                        FromNumber = 3,
                        ToNumber = 18,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 24,
                        FinalScore = 76
                    },
                    new DailyReview
                    {
                        Id = 99,
                        StudentID = 16,
                        Date = new DateOnly(2025, 07, 26),
                        FromSurah = "الكوثر",
                        ToSurah = "الإخلاص",
                        FromNumber = 3,
                        ToNumber = 2,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 16,
                        FinalScore = 84
                    },
                    new DailyReview
                    {
                        Id = 100,
                        StudentID = 6,
                        Date = new DateOnly(2025, 07, 25),
                        FromSurah = "الإخلاص",
                        ToSurah = "الفلق",
                        FromNumber = 1,
                        ToNumber = 5,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 39,
                        FinalScore = 61
                    },
                    new DailyReview
                    {
                        Id = 101,
                        StudentID = 54,
                        Date = new DateOnly(2025, 07, 24),
                        FromSurah = "الزمر",
                        ToSurah = "الفلق",
                        FromNumber = 9,
                        ToNumber = 5,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 102,
                        StudentID = 83,
                        Date = new DateOnly(2025, 07, 23),
                        FromSurah = "التحريم",
                        ToSurah = "النبأ",
                        FromNumber = 1,
                        ToNumber = 6,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 103,
                        StudentID = 90,
                        Date = new DateOnly(2025, 07, 22),
                        FromSurah = "الأعلى",
                        ToSurah = "الكوثر",
                        FromNumber = 1,
                        ToNumber = 3,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 40,
                        FinalScore = 60
                    },
                    new DailyReview
                    {
                        Id = 104,
                        StudentID = 82,
                        Date = new DateOnly(2025, 07, 21),
                        FromSurah = "الحشر",
                        ToSurah = "الشرح",
                        FromNumber = 9,
                        ToNumber = 4,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 9,
                        FinalScore = 91
                    },
                    new DailyReview
                    {
                        Id = 105,
                        StudentID = 85,
                        Date = new DateOnly(2025, 07, 20),
                        FromSurah = "البقرة",
                        ToSurah = "الشورى",
                        FromNumber = 4,
                        ToNumber = 24,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 14,
                        FinalScore = 86
                    },
                    new DailyReview
                    {
                        Id = 106,
                        StudentID = 19,
                        Date = new DateOnly(2025, 07, 19),
                        FromSurah = "الأنفال",
                        ToSurah = "الروم",
                        FromNumber = 5,
                        ToNumber = 5,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 23,
                        FinalScore = 77
                    },
                    new DailyReview
                    {
                        Id = 107,
                        StudentID = 3,
                        Date = new DateOnly(2025, 07, 18),
                        FromSurah = "الأحقاف",
                        ToSurah = "الأحقاف",
                        FromNumber = 1,
                        ToNumber = 24,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    },
                    new DailyReview
                    {
                        Id = 108,
                        StudentID = 54,
                        Date = new DateOnly(2025, 07, 17),
                        FromSurah = "يونس",
                        ToSurah = "يونس",
                        FromNumber = 7,
                        ToNumber = 43,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 22,
                        FinalScore = 78
                    },
                    new DailyReview
                    {
                        Id = 109,
                        StudentID = 76,
                        Date = new DateOnly(2025, 07, 16),
                        FromSurah = "النازعات",
                        ToSurah = "العاديات",
                        FromNumber = 2,
                        ToNumber = 8,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 31,
                        FinalScore = 69
                    },
                    new DailyReview
                    {
                        Id = 110,
                        StudentID = 63,
                        Date = new DateOnly(2025, 07, 15),
                        FromSurah = "الإنسان",
                        ToSurah = "الإنسان",
                        FromNumber = 16,
                        ToNumber = 29,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 9,
                        FinalScore = 91
                    },
                    new DailyReview
                    {
                        Id = 111,
                        StudentID = 31,
                        Date = new DateOnly(2025, 07, 14),
                        FromSurah = "نوح",
                        ToSurah = "نوح",
                        FromNumber = 14,
                        ToNumber = 21,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 39,
                        FinalScore = 61
                    },
                    new DailyReview
                    {
                        Id = 112,
                        StudentID = 23,
                        Date = new DateOnly(2025, 07, 13),
                        FromSurah = "يس",
                        ToSurah = "يس",
                        FromNumber = 16,
                        ToNumber = 76,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 39,
                        FinalScore = 61
                    },
                    new DailyReview
                    {
                        Id = 113,
                        StudentID = 59,
                        Date = new DateOnly(2025, 07, 12),
                        FromSurah = "المنافقون",
                        ToSurah = "العلق",
                        FromNumber = 6,
                        ToNumber = 1,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 25,
                        FinalScore = 75
                    },
                    new DailyReview
                    {
                        Id = 114,
                        StudentID = 20,
                        Date = new DateOnly(2025, 07, 11),
                        FromSurah = "الذاريات",
                        ToSurah = "الليل",
                        FromNumber = 6,
                        ToNumber = 2,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 115,
                        StudentID = 52,
                        Date = new DateOnly(2025, 07, 10),
                        FromSurah = "يونس",
                        ToSurah = "يونس",
                        FromNumber = 19,
                        ToNumber = 53,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 27,
                        FinalScore = 73
                    },
                    new DailyReview
                    {
                        Id = 116,
                        StudentID = 22,
                        Date = new DateOnly(2025, 07, 09),
                        FromSurah = "العاديات",
                        ToSurah = "العاديات",
                        FromNumber = 4,
                        ToNumber = 9,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 11,
                        FinalScore = 89
                    },
                    new DailyReview
                    {
                        Id = 117,
                        StudentID = 40,
                        Date = new DateOnly(2025, 07, 08),
                        FromSurah = "الدخان",
                        ToSurah = "الدخان",
                        FromNumber = 5,
                        ToNumber = 25,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 118,
                        StudentID = 16,
                        Date = new DateOnly(2025, 07, 07),
                        FromSurah = "عبس",
                        ToSurah = "العصر",
                        FromNumber = 5,
                        ToNumber = 2,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 19,
                        FinalScore = 81
                    },
                    new DailyReview
                    {
                        Id = 119,
                        StudentID = 99,
                        Date = new DateOnly(2025, 07, 06),
                        FromSurah = "الإنشقاق",
                        ToSurah = "الماعون",
                        FromNumber = 9,
                        ToNumber = 2,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 120,
                        StudentID = 31,
                        Date = new DateOnly(2025, 07, 05),
                        FromSurah = "الطور",
                        ToSurah = "النازعات",
                        FromNumber = 8,
                        ToNumber = 40,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 121,
                        StudentID = 74,
                        Date = new DateOnly(2025, 07, 04),
                        FromSurah = "الرعد",
                        ToSurah = "الحجر",
                        FromNumber = 10,
                        ToNumber = 76,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 122,
                        StudentID = 88,
                        Date = new DateOnly(2025, 07, 03),
                        FromSurah = "التغابن",
                        ToSurah = "الطلاق",
                        FromNumber = 7,
                        ToNumber = 10,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 20,
                        FinalScore = 80
                    },
                    new DailyReview
                    {
                        Id = 123,
                        StudentID = 82,
                        Date = new DateOnly(2025, 07, 02),
                        FromSurah = "المنافقون",
                        ToSurah = "النصر",
                        FromNumber = 9,
                        ToNumber = 2,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 35,
                        FinalScore = 65
                    },
                    new DailyReview
                    {
                        Id = 124,
                        StudentID = 17,
                        Date = new DateOnly(2025, 07, 01),
                        FromSurah = "يس",
                        ToSurah = "الفلق",
                        FromNumber = 2,
                        ToNumber = 2,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 0,
                        FinalScore = 100
                    },
                    new DailyReview
                    {
                        Id = 125,
                        StudentID = 24,
                        Date = new DateOnly(2025, 06, 30),
                        FromSurah = "المسد",
                        ToSurah = "المسد",
                        FromNumber = 1,
                        ToNumber = 2,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 126,
                        StudentID = 15,
                        Date = new DateOnly(2025, 06, 29),
                        FromSurah = "الشمس",
                        ToSurah = "الفيل",
                        FromNumber = 7,
                        ToNumber = 4,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 16,
                        FinalScore = 84
                    },
                    new DailyReview
                    {
                        Id = 127,
                        StudentID = 12,
                        Date = new DateOnly(2025, 06, 28),
                        FromSurah = "الصف",
                        ToSurah = "الكافرون",
                        FromNumber = 6,
                        ToNumber = 5,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 34,
                        FinalScore = 66
                    },
                    new DailyReview
                    {
                        Id = 128,
                        StudentID = 49,
                        Date = new DateOnly(2025, 06, 27),
                        FromSurah = "الشرح",
                        ToSurah = "الشرح",
                        FromNumber = 6,
                        ToNumber = 8,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 33,
                        FinalScore = 67
                    },
                    new DailyReview
                    {
                        Id = 129,
                        StudentID = 99,
                        Date = new DateOnly(2025, 06, 26),
                        FromSurah = "ق",
                        ToSurah = "الذاريات",
                        FromNumber = 7,
                        ToNumber = 17,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 3,
                        FinalScore = 97
                    },
                    new DailyReview
                    {
                        Id = 130,
                        StudentID = 40,
                        Date = new DateOnly(2025, 06, 25),
                        FromSurah = "العاديات",
                        ToSurah = "العصر",
                        FromNumber = 2,
                        ToNumber = 3,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 2,
                        FinalScore = 98
                    },
                    new DailyReview
                    {
                        Id = 131,
                        StudentID = 53,
                        Date = new DateOnly(2025, 06, 24),
                        FromSurah = "الزمر",
                        ToSurah = "الزلزلة",
                        FromNumber = 3,
                        ToNumber = 1,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 12,
                        FinalScore = 88
                    },
                    new DailyReview
                    {
                        Id = 132,
                        StudentID = 46,
                        Date = new DateOnly(2025, 06, 23),
                        FromSurah = "المؤمنون",
                        ToSurah = "المؤمنون",
                        FromNumber = 74,
                        ToNumber = 99,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 36,
                        FinalScore = 64
                    },
                    new DailyReview
                    {
                        Id = 133,
                        StudentID = 16,
                        Date = new DateOnly(2025, 06, 22),
                        FromSurah = "مريم",
                        ToSurah = "مريم",
                        FromNumber = 76,
                        ToNumber = 93,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 10,
                        FinalScore = 90
                    },
                    new DailyReview
                    {
                        Id = 134,
                        StudentID = 22,
                        Date = new DateOnly(2025, 06, 21),
                        FromSurah = "ق",
                        ToSurah = "ق",
                        FromNumber = 38,
                        ToNumber = 41,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 18,
                        FinalScore = 82
                    },
                    new DailyReview
                    {
                        Id = 135,
                        StudentID = 67,
                        Date = new DateOnly(2025, 06, 20),
                        FromSurah = "الفلق",
                        ToSurah = "الناس",
                        FromNumber = 1,
                        ToNumber = 6,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 32,
                        FinalScore = 68
                    },
                    new DailyReview
                    {
                        Id = 136,
                        StudentID = 98,
                        Date = new DateOnly(2025, 06, 19),
                        FromSurah = "الطلاق",
                        ToSurah = "قريش",
                        FromNumber = 3,
                        ToNumber = 2,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 32,
                        FinalScore = 68
                    },
                    new DailyReview
                    {
                        Id = 137,
                        StudentID = 82,
                        Date = new DateOnly(2025, 06, 18),
                        FromSurah = "الغاشية",
                        ToSurah = "الهمزة",
                        FromNumber = 7,
                        ToNumber = 4,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 39,
                        FinalScore = 61
                    },
                    new DailyReview
                    {
                        Id = 138,
                        StudentID = 16,
                        Date = new DateOnly(2025, 06, 17),
                        FromSurah = "الماعون",
                        ToSurah = "الماعون",
                        FromNumber = 4,
                        ToNumber = 7,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 19,
                        FinalScore = 81
                    },
                    new DailyReview
                    {
                        Id = 139,
                        StudentID = 91,
                        Date = new DateOnly(2025, 06, 16),
                        FromSurah = "التكوير",
                        ToSurah = "التكوير",
                        FromNumber = 6,
                        ToNumber = 22,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 6,
                        FinalScore = 94
                    },
                    new DailyReview
                    {
                        Id = 140,
                        StudentID = 32,
                        Date = new DateOnly(2025, 06, 15),
                        FromSurah = "النساء",
                        ToSurah = "النساء",
                        FromNumber = 117,
                        ToNumber = 123,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 141,
                        StudentID = 18,
                        Date = new DateOnly(2025, 06, 14),
                        FromSurah = "الصافات",
                        ToSurah = "الفيل",
                        FromNumber = 3,
                        ToNumber = 3,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 7,
                        FinalScore = 93
                    },
                    new DailyReview
                    {
                        Id = 142,
                        StudentID = 55,
                        Date = new DateOnly(2025, 06, 13),
                        FromSurah = "البقرة",
                        ToSurah = "البقرة",
                        FromNumber = 203,
                        ToNumber = 255,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 15,
                        FinalScore = 85
                    },
                    new DailyReview
                    {
                        Id = 143,
                        StudentID = 24,
                        Date = new DateOnly(2025, 06, 12),
                        FromSurah = "قريش",
                        ToSurah = "قريش",
                        FromNumber = 3,
                        ToNumber = 3,
                        AppreciationID = 2,
                        AppreciationName = "جيد جدا",
                        BaseScore = 100,
                        Penalty = 13,
                        FinalScore = 87
                    },
                    new DailyReview
                    {
                        Id = 144,
                        StudentID = 51,
                        Date = new DateOnly(2025, 06, 11),
                        FromSurah = "الشمس",
                        ToSurah = "البينة",
                        FromNumber = 10,
                        ToNumber = 6,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 34,
                        FinalScore = 66
                    },
                    new DailyReview
                    {
                        Id = 145,
                        StudentID = 80,
                        Date = new DateOnly(2025, 06, 10),
                        FromSurah = "التكوير",
                        ToSurah = "الغاشية",
                        FromNumber = 6,
                        ToNumber = 15,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 29,
                        FinalScore = 71
                    },
                    new DailyReview
                    {
                        Id = 146,
                        StudentID = 53,
                        Date = new DateOnly(2025, 06, 09),
                        FromSurah = "الليل",
                        ToSurah = "العصر",
                        FromNumber = 6,
                        ToNumber = 2,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 27,
                        FinalScore = 73
                    },
                    new DailyReview
                    {
                        Id = 147,
                        StudentID = 3,
                        Date = new DateOnly(2025, 06, 08),
                        FromSurah = "الحج",
                        ToSurah = "الفلق",
                        FromNumber = 3,
                        ToNumber = 4,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 10,
                        FinalScore = 90
                    },
                    new DailyReview
                    {
                        Id = 148,
                        StudentID = 98,
                        Date = new DateOnly(2025, 06, 07),
                        FromSurah = "الملك",
                        ToSurah = "الشمس",
                        FromNumber = 5,
                        ToNumber = 4,
                        AppreciationID = 1,
                        AppreciationName = "ممتاز",
                        BaseScore = 100,
                        Penalty = 2,
                        FinalScore = 98
                    },
                    new DailyReview
                    {
                        Id = 149,
                        StudentID = 76,
                        Date = new DateOnly(2025, 06, 06),
                        FromSurah = "الرحمن",
                        ToSurah = "الصف",
                        FromNumber = 5,
                        ToNumber = 11,
                        AppreciationID = 4,
                        AppreciationName = "مقبول",
                        BaseScore = 100,
                        Penalty = 37,
                        FinalScore = 63
                    },
                    new DailyReview
                    {
                        Id = 150,
                        StudentID = 18,
                        Date = new DateOnly(2025, 06, 05),
                        FromSurah = "الفلق",
                        ToSurah = "الفلق",
                        FromNumber = 4,
                        ToNumber = 5,
                        AppreciationID = 3,
                        AppreciationName = "جيد",
                        BaseScore = 100,
                        Penalty = 28,
                        FinalScore = 72
                    }
            );

        }
    }
}
