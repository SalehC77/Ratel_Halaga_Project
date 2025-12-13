using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class AcademicYearConfiguration : IEntityTypeConfiguration<AcademicYear>
    {
        public void Configure(EntityTypeBuilder<AcademicYear> builder)
        {
            builder.ToTable("AcademicYear");

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).HasColumnName("ID");

            builder.Property(e => e.DateOfBeginYear).HasColumnType("date");
            builder.Property(e => e.DateOfEndYear).HasColumnType("date");
            builder.Property(e => e.StudentRegistrationSuspensionDate).HasColumnType("date");

            // Seed Arabic data
            builder.HasData(
                new AcademicYear { Id = 1,  DateOfBeginYear = new DateOnly(2019, 9, 1), DateOfEndYear = new DateOnly(2020, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2019, 12, 15) },
                new AcademicYear { Id = 2,  DateOfBeginYear = new DateOnly(2020, 9, 1), DateOfEndYear = new DateOnly(2021, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2020, 12, 15) },
                new AcademicYear { Id = 3, DateOfBeginYear = new DateOnly(2021, 9, 1), DateOfEndYear = new DateOnly(2022, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2021, 12, 15) },
                new AcademicYear { Id = 4, DateOfBeginYear = new DateOnly(2022, 9, 1), DateOfEndYear = new DateOnly(2023, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2022, 12, 15) },
                new AcademicYear { Id = 5, DateOfBeginYear = new DateOnly(2023, 9, 1), DateOfEndYear = new DateOnly(2024, 6, 30), IsActive = true, StudentRegistrationSuspensionDate = new DateOnly(2023, 12, 15) },
                new AcademicYear { Id = 6, DateOfBeginYear = new DateOnly(2024, 9, 1), DateOfEndYear = new DateOnly(2025, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2024, 12, 15) },
                new AcademicYear { Id = 7, DateOfBeginYear = new DateOnly(2025, 9, 1), DateOfEndYear = new DateOnly(2026, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2025, 12, 15) },
                new AcademicYear { Id = 8, DateOfBeginYear = new DateOnly(2026, 9, 1), DateOfEndYear = new DateOnly(2027, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2026, 12, 15) },
                new AcademicYear { Id = 9, DateOfBeginYear = new DateOnly(2027, 9, 1), DateOfEndYear = new DateOnly(2028, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2027, 12, 15) },
                new AcademicYear { Id = 10, DateOfBeginYear = new DateOnly(2028, 9, 1), DateOfEndYear = new DateOnly(2029, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2028, 12, 15) },
                new AcademicYear { Id = 11, DateOfBeginYear = new DateOnly(2029, 9, 1), DateOfEndYear = new DateOnly(2030, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2029, 12, 15) },
                new AcademicYear { Id = 12, DateOfBeginYear = new DateOnly(2030, 9, 1), DateOfEndYear = new DateOnly(2031, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2030, 12, 15) },
                new AcademicYear { Id = 13, DateOfBeginYear = new DateOnly(2031, 9, 1), DateOfEndYear = new DateOnly(2032, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2031, 12, 15) },
                new AcademicYear { Id = 14, DateOfBeginYear = new DateOnly(2032, 9, 1), DateOfEndYear = new DateOnly(2033, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2032, 12, 15) },
                new AcademicYear { Id = 15, DateOfBeginYear = new DateOnly(2033, 9, 1), DateOfEndYear = new DateOnly(2034, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2033, 12, 15) },
                new AcademicYear { Id = 16, DateOfBeginYear = new DateOnly(2034, 9, 1), DateOfEndYear = new DateOnly(2035, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2034, 12, 15) },
                new AcademicYear { Id = 17, DateOfBeginYear = new DateOnly(2035, 9, 1), DateOfEndYear = new DateOnly(2036, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2035, 12, 15) },
                new AcademicYear { Id = 18, DateOfBeginYear = new DateOnly(2036, 9, 1), DateOfEndYear = new DateOnly(2037, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2036, 12, 15) },
                new AcademicYear { Id = 19, DateOfBeginYear = new DateOnly(2037, 9, 1), DateOfEndYear = new DateOnly(2038, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2037, 12, 15) },
                new AcademicYear {  Id = 20, DateOfBeginYear = new DateOnly(2038, 9, 1), DateOfEndYear = new DateOnly(2039, 6, 30), IsActive = false, StudentRegistrationSuspensionDate = new DateOnly(2038, 12, 15) }
            );

        }
    }
}
