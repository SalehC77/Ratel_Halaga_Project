using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;
using Ratel_Api.Shared.enums;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class StudentAttendanceConfiguration : IEntityTypeConfiguration<StudentAttendance>
    {
        public void Configure(EntityTypeBuilder<StudentAttendance> builder)
        {
            builder.ToTable("StudentAttendance");


            builder.HasOne(x => x.Student)
                .WithMany(x => x.StudentAttendance)
                .HasForeignKey(x => x.StudentId)
                .IsRequired()        
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.halaqa)
               .WithMany(x => x.StudentAttendances)
               .HasForeignKey(x => x.HalaqaId)
                .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(sa => new { sa.HalaqaId, sa.StudentId, sa.date })
           .IsUnique() 
           .HasDatabaseName("UQ_StudentAttendance_Composite");
                           builder.HasData(
new StudentAttendance
{
Id = 1,
StudentId = 1,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 2,
StudentId = 2,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 3,
StudentId = 3,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 4,
StudentId = 4,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 5,
StudentId = 5,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 6,
StudentId = 6,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 7,
StudentId = 7,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 8,
StudentId = 8,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 9,
StudentId = 9,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 10,
StudentId = 10,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 11,
StudentId = 11,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-0),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 12,
StudentId = 12,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-11),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 13,
StudentId = 13,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-12),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 14,
StudentId = 14,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-13),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 15,
StudentId = 15,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-14),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 16,
StudentId = 16,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-15),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 17,
StudentId = 17,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-16),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 18,
StudentId = 18,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-17),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 19,
StudentId = 19,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-18),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 20,
StudentId = 20,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-19),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 21,
StudentId = 21,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-20),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 22,
StudentId = 22,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-21),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 23,
StudentId = 23,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-22),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 24,
StudentId = 24,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-23),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 25,
StudentId = 25,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-24),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 26,
StudentId = 26,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-25),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 27,
StudentId = 27,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-26),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 28,
StudentId = 28,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-27),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 29,
StudentId = 29,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-28),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 30,
StudentId = 30,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-29),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 31,
StudentId = 31,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-30),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 32,
StudentId = 32,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-31),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 33,
StudentId = 33,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-32),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 34,
StudentId = 34,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-33),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 35,
StudentId = 35,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-34),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 36,
StudentId = 36,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-35),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 37,
StudentId = 37,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-36),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 38,
StudentId = 38,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-37),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 39,
StudentId = 39,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-38),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 40,
StudentId = 40,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-39),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 41,
StudentId = 41,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-40),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 42,
StudentId = 42,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-41),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 43,
StudentId = 43,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-42),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 44,
StudentId = 44,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-43),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 45,
StudentId = 45,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-44),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 46,
StudentId = 46,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-45),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 47,
StudentId = 47,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-46),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 48,
StudentId = 48,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-47),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 49,
StudentId = 49,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-48),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 50,
StudentId = 50,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-49),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 51,
StudentId = 51,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-50),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 52,
StudentId = 52,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-51),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 53,
StudentId = 53,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-52),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 54,
StudentId = 54,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-53),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 55,
StudentId = 55,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-54),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 56,
StudentId = 56,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-55),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 57,
StudentId = 57,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-56),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 58,
StudentId = 58,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-57),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 59,
StudentId = 59,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-58),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 60,
StudentId = 60,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-59),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 61,
StudentId = 61,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-60),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 62,
StudentId = 62,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-61),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 63,
StudentId = 63,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-62),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 64,
StudentId = 64,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-63),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 65,
StudentId = 65,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-64),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 66,
StudentId = 66,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-65),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 67,
StudentId = 67,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-66),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 68,
StudentId = 68,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-67),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 69,
StudentId = 69,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-68),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 70,
StudentId = 70,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-69),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 71,
StudentId = 71,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-70),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 72,
StudentId = 72,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-71),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 73,
StudentId = 73,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-72),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 74,
StudentId = 74,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-73),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 75,
StudentId = 75,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-74),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 76,
StudentId = 76,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-75),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 77,
StudentId = 77,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-76),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 78,
StudentId = 78,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-77),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 79,
StudentId = 79,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-78),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 80,
StudentId = 80,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-79),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 81,
StudentId = 81,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-80),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 82,
StudentId = 82,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-81),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 83,
StudentId = 83,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-82),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 84,
StudentId = 84,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-83),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 85,
StudentId = 85,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-84),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 86,
StudentId = 86,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-85),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 87,
StudentId = 87,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-86),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 88,
StudentId = 88,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-87),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 89,
StudentId = 89,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-88),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 90,
StudentId = 90,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-89),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 91,
StudentId = 91,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-90),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 92,
StudentId = 92,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-91),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 93,
StudentId = 93,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-92),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 94,
StudentId = 94,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-93),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 95,
StudentId = 95,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-94),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 96,
StudentId = 96,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-95),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 97,
StudentId = 97,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-96),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 98,
StudentId = 98,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-97),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 99,
StudentId = 99,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-98),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 100,
StudentId = 100,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-99),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 101,
StudentId = 1,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-100),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 102,
StudentId = 2,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-101),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 103,
StudentId = 3,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-102),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 104,
StudentId = 4,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-103),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 105,
StudentId = 5,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-104),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 106,
StudentId = 6,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-105),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 107,
StudentId = 7,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-106),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 108,
StudentId = 8,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-107),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 109,
StudentId = 9,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-108),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 110,
StudentId = 10,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-109),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 111,
StudentId = 11,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-110),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 112,
StudentId = 12,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-111),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 113,
StudentId = 13,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-112),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 114,
StudentId = 14,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-113),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 115,
StudentId = 15,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-114),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 116,
StudentId = 16,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-115),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 117,
StudentId = 17,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-116),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 118,
StudentId = 18,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-117),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 119,
StudentId = 19,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-118),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 120,
StudentId = 20,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-119),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 121,
StudentId = 21,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-120),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 122,
StudentId = 22,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-121),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 123,
StudentId = 23,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-122),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 124,
StudentId = 24,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-123),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 125,
StudentId = 25,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-124),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 126,
StudentId = 26,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-125),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 127,
StudentId = 27,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-126),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 128,
StudentId = 28,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-127),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 129,
StudentId = 29,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-128),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 130,
StudentId = 30,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-129),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 131,
StudentId = 31,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-130),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 132,
StudentId = 32,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-131),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 133,
StudentId = 33,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-132),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 134,
StudentId = 34,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-133),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 135,
StudentId = 35,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-134),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 136,
StudentId = 36,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-135),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 137,
StudentId = 37,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-136),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 138,
StudentId = 38,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-137),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 139,
StudentId = 39,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-138),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 140,
StudentId = 40,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-139),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 141,
StudentId = 41,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-140),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 142,
StudentId = 42,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-141),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 143,
StudentId = 43,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-142),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 144,
StudentId = 44,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-143),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 145,
StudentId = 45,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-144),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 146,
StudentId = 46,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-145),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 147,
StudentId = 47,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-146),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 148,
StudentId = 48,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-147),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 149,
StudentId = 49,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-148),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 150,
StudentId = 50,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-149),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 151,
StudentId = 51,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-150),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 152,
StudentId = 52,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-151),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 153,
StudentId = 53,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-152),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 154,
StudentId = 54,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-153),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 155,
StudentId = 55,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-154),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 156,
StudentId = 56,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-155),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 157,
StudentId = 57,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-156),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 158,
StudentId = 58,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-157),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 159,
StudentId = 59,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-158),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 160,
StudentId = 60,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-159),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 161,
StudentId = 61,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-160),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 162,
StudentId = 62,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-161),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 163,
StudentId = 63,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-162),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 164,
StudentId = 64,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-163),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 165,
StudentId = 65,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-164),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 166,
StudentId = 66,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-165),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 167,
StudentId = 67,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-166),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 168,
StudentId = 68,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-167),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 169,
StudentId = 69,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-168),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 170,
StudentId = 70,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-169),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 171,
StudentId = 71,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-170),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 172,
StudentId = 72,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-171),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 173,
StudentId = 73,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-172),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 174,
StudentId = 74,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-173),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 175,
StudentId = 75,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-174),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 176,
StudentId = 76,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-175),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 177,
StudentId = 77,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-176),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 178,
StudentId = 78,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-177),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 179,
StudentId = 79,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-178),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 180,
StudentId = 80,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-179),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 181,
StudentId = 81,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-180),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 182,
StudentId = 82,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-181),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 183,
StudentId = 83,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-182),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 184,
StudentId = 84,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-183),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 185,
StudentId = 85,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-184),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 186,
StudentId = 86,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-185),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 187,
StudentId = 87,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-186),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 188,
StudentId = 88,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-187),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 189,
StudentId = 89,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-188),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 190,
StudentId = 90,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-189),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 191,
StudentId = 91,
HalaqaId = 1,
date = new DateOnly(2023, 12, 31).AddDays(-190),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 192,
StudentId = 92,
HalaqaId = 2,
date = new DateOnly(2023, 12, 31).AddDays(-191),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 193,
StudentId = 93,
HalaqaId = 3,
date = new DateOnly(2023, 12, 31).AddDays(-192),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 194,
StudentId = 94,
HalaqaId = 4,
date = new DateOnly(2023, 12, 31).AddDays(-193),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 195,
StudentId = 95,
HalaqaId = 5,
date = new DateOnly(2023, 12, 31).AddDays(-194),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 196,
StudentId = 96,
HalaqaId = 6,
date = new DateOnly(2023, 12, 31).AddDays(-195),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 197,
StudentId = 97,
HalaqaId = 7,
date = new DateOnly(2023, 12, 31).AddDays(-196),
AttendanceStatus = AttendanceStatus.Present
},
new StudentAttendance
{
Id = 198,
StudentId = 98,
HalaqaId = 8,
date = new DateOnly(2023, 12, 31).AddDays(-197),
AttendanceStatus = AttendanceStatus.Late
},
new StudentAttendance
{
Id = 199,
StudentId = 99,
HalaqaId = 9,
date = new DateOnly(2023, 12, 31).AddDays(-198),
AttendanceStatus = AttendanceStatus.Absent
},
new StudentAttendance
{
Id = 200,
StudentId = 100,
HalaqaId = 10,
date = new DateOnly(2023, 12, 31).AddDays(-199),
AttendanceStatus = AttendanceStatus.Present
}
);

        }

    }
}
