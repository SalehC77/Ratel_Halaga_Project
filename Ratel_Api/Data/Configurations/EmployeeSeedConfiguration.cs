using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
 

    public class EmployeeSeedConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasData(new Employee
            {
                EmployeeId = 1,
                PersonId = 1,
                JobTitle = "مدير النظام",
                Education = "بكالوريوس",
                Experience = "5 سنوات",
                Courses = "دورة إدارة النظام",
                NationalId = "1234567890",
                MaritalStatus = "أعزب",
                MemorizationLevel = "10 أجزاء",
                PassportNumber = "P1234567",
                IsMojaz = false,
                UserName="Ammar"
            });
        }
    }
}
