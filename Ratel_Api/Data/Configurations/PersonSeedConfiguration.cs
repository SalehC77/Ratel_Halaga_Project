using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class PersonSeedConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasData(new Person
            {
                PersonId = 1,
                FullName = "مشرف النظام",
                PhoneNumber = "777777777",
                Address = "اليمن - صنعاء",
                BirthDate = new DateTime(1990, 1, 1)
            });
        }
    }
}
