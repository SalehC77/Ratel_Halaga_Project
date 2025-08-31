using Ratel_Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ratel_Api.Data.Configurations
{
    public class ManhajConfiguration : IEntityTypeConfiguration<Manhaj>
    {
        public void Configure(EntityTypeBuilder<Manhaj> builder)
        {
            builder.ToTable("Manhaj");

            builder.HasKey(e => e.ManhajId);
            builder.Property(e => e.ManhajId).HasColumnName("ManhajID");

            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(true);


            builder.Property(e => e.Picture)
                .HasMaxLength(255)
                .IsUnicode(false);

            // Seed data
            builder.HasData(
                 new Manhaj
                 {
                     ManhajId = 1,
                     Name = "���� �������",
                     Picture = @"C:\Users\User\Pictures\tajweed.jpg",
                     Goals = "����� ����� �������"
                 },
                 new Manhaj
                 {
                     ManhajId = 2,
                     Name = "���� �������",
                     Picture = @"C:\Users\User\Pictures\tohfat-alatfal.jpg",
                     Goals = "����� ������� ����� �������"
                 },
                 new Manhaj
                 {
                     ManhajId = 3,
                     Name = "�������",
                     Picture = @"C:\Users\User\Pictures\jazariya.jpg",
                     Goals = "��� ����� ������� ������ ������"
                 },
                 new Manhaj
                 {
                     ManhajId = 4,
                     Name = "�������� �������",
                     Picture = @"C:\Users\User\Pictures\arbaoon-nawawi.jpg",
                     Goals = "��� ���� �������� �������"
                 },
                 new Manhaj
                 {
                     ManhajId = 5,
                     Name = "���� ��������",
                     Picture = @"C:\Users\User\Pictures\riyad-al-salihin.jpg",
                     Goals = "���� ������� ������� ���������"
                 }
             );
        }
    }
}
