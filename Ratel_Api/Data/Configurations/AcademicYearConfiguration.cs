using Ratel_Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ratel_Api.Data.Configurations
{
    public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
    {
        public void Configure(EntityTypeBuilder<AcademicYear> builder)
        {
            builder.ToTable("AcademicYear");

            builder.HasKey(e => e.AcademicYearId);
            builder.Property(e => e.AcademicYearId).HasColumnName("AcademicYearID");

            builder.Property(e => e.AcademicYear1)
                .HasMaxLength(50)
                .HasColumnName("AcademicYear");

            builder.Property(e => e.DateOfBeginYear).HasColumnType("date");
            builder.Property(e => e.DateOfEndYear).HasColumnType("date");
            builder.Property(e => e.StudentRegistrationSuspensionDate).HasColumnType("date");

            // Seed Arabic data
            builder.HasData(
                new AcademicYear { AcademicYearId = 1, AcademicYear1 = "1440/1441", DateOfBeginYear = new DateOnly(2019, 9, 1), DateOfEndYear = new DateOnly(2020, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2019, 12, 15) },
                new AcademicYear { AcademicYearId = 2, AcademicYear1 = "1441/1442", DateOfBeginYear = new DateOnly(2020, 9, 1), DateOfEndYear = new DateOnly(2021, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2020, 12, 15) },
                new AcademicYear { AcademicYearId = 3, AcademicYear1 = "1442/1443", DateOfBeginYear = new DateOnly(2021, 9, 1), DateOfEndYear = new DateOnly(2022, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2021, 12, 15) },
                new AcademicYear { AcademicYearId = 4, AcademicYear1 = "1443/1444", DateOfBeginYear = new DateOnly(2022, 9, 1), DateOfEndYear = new DateOnly(2023, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2022, 12, 15) },
                new AcademicYear { AcademicYearId = 5, AcademicYear1 = "1444/1445", DateOfBeginYear = new DateOnly(2023, 9, 1), DateOfEndYear = new DateOnly(2024, 6, 30), IsActive = true, StudentRegistrationSuspensionDate = new DateOnly(2023, 12, 15) },
                new AcademicYear { AcademicYearId = 6, AcademicYear1 = "1445/1446", DateOfBeginYear = new DateOnly(2024, 9, 1), DateOfEndYear = new DateOnly(2025, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2024, 12, 15) },
                new AcademicYear { AcademicYearId = 7, AcademicYear1 = "1446/1447", DateOfBeginYear = new DateOnly(2025, 9, 1), DateOfEndYear = new DateOnly(2026, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2025, 12, 15) },
                new AcademicYear { AcademicYearId = 8, AcademicYear1 = "1447/1448", DateOfBeginYear = new DateOnly(2026, 9, 1), DateOfEndYear = new DateOnly(2027, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2026, 12, 15) },
                new AcademicYear { AcademicYearId = 9, AcademicYear1 = "1448/1449", DateOfBeginYear = new DateOnly(2027, 9, 1), DateOfEndYear = new DateOnly(2028, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2027, 12, 15) },
                new AcademicYear { AcademicYearId = 10, AcademicYear1 = "1449/1450", DateOfBeginYear = new DateOnly(2028, 9, 1), DateOfEndYear = new DateOnly(2029, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2028, 12, 15) },
                new AcademicYear { AcademicYearId = 11, AcademicYear1 = "1450/1451", DateOfBeginYear = new DateOnly(2029, 9, 1), DateOfEndYear = new DateOnly(2030, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2029, 12, 15) },
                new AcademicYear { AcademicYearId = 12, AcademicYear1 = "1451/1452", DateOfBeginYear = new DateOnly(2030, 9, 1), DateOfEndYear = new DateOnly(2031, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2030, 12, 15) },
                new AcademicYear { AcademicYearId = 13, AcademicYear1 = "1452/1453", DateOfBeginYear = new DateOnly(2031, 9, 1), DateOfEndYear = new DateOnly(2032, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2031, 12, 15) },
                new AcademicYear { AcademicYearId = 14, AcademicYear1 = "1453/1454", DateOfBeginYear = new DateOnly(2032, 9, 1), DateOfEndYear = new DateOnly(2033, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2032, 12, 15) },
                new AcademicYear { AcademicYearId = 15, AcademicYear1 = "1454/1455", DateOfBeginYear = new DateOnly(2033, 9, 1), DateOfEndYear = new DateOnly(2034, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2033, 12, 15) },
                new AcademicYear { AcademicYearId = 16, AcademicYear1 = "1455/1456", DateOfBeginYear = new DateOnly(2034, 9, 1), DateOfEndYear = new DateOnly(2035, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2034, 12, 15) },
                new AcademicYear { AcademicYearId = 17, AcademicYear1 = "1456/1457", DateOfBeginYear = new DateOnly(2035, 9, 1), DateOfEndYear = new DateOnly(2036, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2035, 12, 15) },
                new AcademicYear { AcademicYearId = 18, AcademicYear1 = "1457/1458", DateOfBeginYear = new DateOnly(2036, 9, 1), DateOfEndYear = new DateOnly(2037, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2036, 12, 15) },
                new AcademicYear { AcademicYearId = 19, AcademicYear1 = "1458/1459", DateOfBeginYear = new DateOnly(2037, 9, 1), DateOfEndYear = new DateOnly(2038, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2037, 12, 15) },
                new AcademicYear { AcademicYearId = 20, AcademicYear1 = "1459/1460", DateOfBeginYear = new DateOnly(2038, 9, 1), DateOfEndYear = new DateOnly(2039, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2038, 12, 15) }
            );

        }
    }
}
