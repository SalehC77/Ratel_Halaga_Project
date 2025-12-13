using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class ActivitiesConfiguration : IEntityTypeConfiguration<Activity>
    {
        public void Configure(EntityTypeBuilder<Activity> builder)
        {




            builder.HasData(
             new Activity { Id = 1, Name = "مسابقة القرآن", Description = "مسابقة لحفظ وتلاوة القرآن الكريم"},
             new Activity { Id = 2, Name = "رحلة طلابية", Description = "رحلة علمية وثقافية" },
             new Activity { Id = 3, Name = "حفل ختامي", Description = "تكريم الطلاب المتميزين" },
             new Activity { Id = 4, Name = "ورشة تعليم", Description = "تدريب على مهارات الخطابة" },
             new Activity { Id = 5, Name = "يوم مفتوح", Description = "أنشطة متنوعة للطلاب" },
             new Activity { Id = 6, Name = "برنامج صيفي", Description = "أنشطة خلال الإجازة الصيفية" },
             new Activity { Id = 7, Name = "محاضرة توجيهية", Description = "نصائح حول الحفظ والمراجعة" },
             new Activity { Id = 8, Name = "حملة تطوعية", Description = "مشاركة في خدمة المجتمع" },
             new Activity { Id = 9, Name = "معرض علمي", Description = "عرض مشاريع وأعمال الطلاب" },
             new Activity { Id = 10, Name = "دورة تجويد", Description = "تحسين التلاوة ومخارج الحروف" }
         );
        }
    }
}