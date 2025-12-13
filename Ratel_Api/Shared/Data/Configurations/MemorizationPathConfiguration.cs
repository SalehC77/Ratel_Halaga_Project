using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class MemorizationPathConfiguration : IEntityTypeConfiguration<MemorizationPath>
    {
        public void Configure(EntityTypeBuilder<MemorizationPath> builder)
        {
            builder.ToTable("MemorizationPath");



            builder.Property(e => e.MemorizeFrom)
                .HasMaxLength(50)
                .IsUnicode(true);

            builder.Property(e => e.MemorizeTo)
                .HasMaxLength(50)
                .IsUnicode(true);

            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(true);

            builder.HasData(
                new MemorizationPath { Id = 1, MemorizeFrom = "«·‰«”", MemorizeTo = "«·–«—Ì« ", Name = "«·„” ÊÏ «·√Ê·" },
                new MemorizationPath { Id = 2, MemorizeFrom = "ﬁ", MemorizeTo = "«·‘⁄—«¡", Name = "«·„” ÊÏ «·À«‰Ì" },
                new MemorizationPath { Id = 3, MemorizeFrom = "«·›—ﬁ«‰", MemorizeTo = "«·—⁄œ", Name = "«·„” ÊÏ «·À«·À" },
                new MemorizationPath { Id = 4, MemorizeFrom = "ÌÊ”›", MemorizeTo = "«·√‰⁄«„", Name = "«·„” ÊÏ «·—«»⁄" },
                new MemorizationPath { Id = 5, MemorizeFrom = "«·„«∆œ…", MemorizeTo = "«·›« Õ…", Name = "«·„” ÊÏ «·Œ«„”" }
            );
        }
    }
}
