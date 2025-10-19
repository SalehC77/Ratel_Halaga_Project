using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Entities;

namespace Ratel_Api.Data.Configurations
{
    public class ManhajConfiguration : IEntityTypeConfiguration<Manhaj>
    {
        public void Configure(EntityTypeBuilder<Manhaj> builder)
        {
            builder.ToTable("Manhaj");

            builder.HasKey(e => e.ManahjID);
            builder.Property(e => e.ManahjID).HasColumnName("ManhajID");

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
                     ManahjID = 1,
                     Name = "���� �������",
                     Picture = @"C:\Users\User\Pictures\tajweed.jpg",
                     Goals = "����� ����� �������"
                 },
                 new Manhaj
                 {
                     ManahjID = 2,
                     Name = "���� �������",
                     Picture = @"C:\Users\User\Pictures\tohfat-alatfal.jpg",
                     Goals = "����� ������� ����� �������"
                 },
                 new Manhaj
                 {
                     ManahjID = 3,
                     Name = "�������",
                     Picture = @"C:\Users\User\Pictures\jazariya.jpg",
                     Goals = "��� ����� ������� ������ ������"
                 },
                 new Manhaj
                 {
                     ManahjID = 4,
                     Name = "�������� �������",
                     Picture = @"C:\Users\User\Pictures\arbaoon-nawawi.jpg",
                     Goals = "��� ���� �������� �������"
                 },
                 new Manhaj
                 {
                     ManahjID = 5,
                     Name = "���� ��������",
                     Picture = @"C:\Users\User\Pictures\riyad-al-salihin.jpg",
                     Goals = "���� ������� ������� ���������"
                 }
             );
        }
    }
}
