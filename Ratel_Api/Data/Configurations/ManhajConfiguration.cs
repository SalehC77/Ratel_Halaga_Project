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
             new Manhaj { ManahjID = 1, Name = "القاعدة النورانية", AuthorName = "محمد نور", NumberOfLessons = 20, TargetAudionce = "مبتدئين", Goals = "تعليم قراءة القرآن", Picture = "/images/manahj/1.jpg" },
             new Manhaj { ManahjID = 2, Name = "التجويد الميسر", AuthorName = "أحمد خليل", NumberOfLessons = 25, TargetAudionce = "متقدمين", Goals = "إتقان أحكام التجويد", Picture = "/images/manahj/2.jpg" },
             new Manhaj { ManahjID = 3, Name = "حفظ جزء عم", AuthorName = "سعيد العمري", NumberOfLessons = 15, TargetAudionce = "أطفال", Goals = "حفظ جزء عم مع التفسير", Picture = "/images/manahj/3.jpg" },
             new Manhaj { ManahjID = 4, Name = "دروس التفسير", AuthorName = "عبدالرحمن السعدي", NumberOfLessons = 30, TargetAudionce = "معلمين", Goals = "توسيع الفهم القرآني", Picture = "/images/manahj/4.jpg" },
             new Manhaj { ManahjID = 5, Name = "أساسيات الحفظ", AuthorName = "سالم الحربي", NumberOfLessons = 18, TargetAudionce = "جميع الفئات", Goals = "تنظيم عملية الحفظ", Picture = "/images/manahj/5.jpg" },
             new Manhaj { ManahjID = 6, Name = "منهج التلاوة الصحيحة", AuthorName = "خالد العتيبي", NumberOfLessons = 22, TargetAudionce = "مبتدئين", Goals = "إتقان التلاوة الصحيحة", Picture = "/images/manahj/6.jpg" },
             new Manhaj { ManahjID = 7, Name = "حفظ جزء تبارك", AuthorName = "محمد البراهيم", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "حفظ جزء تبارك بسهولة", Picture = "/images/manahj/7.jpg" },
             new Manhaj { ManahjID = 8, Name = "منهج التجويد الكامل", AuthorName = "عبدالله السلمي", NumberOfLessons = 35, TargetAudionce = "متقدمين", Goals = "إتقان قواعد التجويد", Picture = "/images/manahj/8.jpg" },
             new Manhaj { ManahjID = 9, Name = "حفظ جزء الربع", AuthorName = "سلمان القحطاني", NumberOfLessons = 14, TargetAudionce = "أطفال", Goals = "تقسيم الجزء إلى دروس سهلة", Picture = "/images/manahj/9.jpg" },
             new Manhaj { ManahjID = 10, Name = "التحفيظ العملي", AuthorName = "أحمد الشمري", NumberOfLessons = 28, TargetAudionce = "جميع الفئات", Goals = "تقنيات الحفظ الفعّال", Picture = "/images/manahj/10.jpg" },
             new Manhaj { ManahjID = 11, Name = "منهج الحفظ المتدرج", AuthorName = "محمد الزهراني", NumberOfLessons = 20, TargetAudionce = "مبتدئين", Goals = "حفظ القرآن خطوة خطوة", Picture = "/images/manahj/11.jpg" },
             new Manhaj { ManahjID = 12, Name = "تجويد الأطفال", AuthorName = "سعيد العسيري", NumberOfLessons = 15, TargetAudionce = "أطفال", Goals = "تعليم التجويد للأطفال", Picture = "/images/manahj/12.jpg" },
             new Manhaj { ManahjID = 13, Name = "حفظ جزء تبارك للأطفال", AuthorName = "خالد الحمادي", NumberOfLessons = 10, TargetAudionce = "أطفال", Goals = "تقسيم الحفظ بطريقة ممتعة", Picture = "/images/manahj/13.jpg" },
             new Manhaj { ManahjID = 14, Name = "التفسير المبسط", AuthorName = "عبدالرحمن المطيري", NumberOfLessons = 25, TargetAudionce = "جميع الفئات", Goals = "فهم القرآن بسهولة", Picture = "/images/manahj/14.jpg" },
             new Manhaj { ManahjID = 15, Name = "حفظ جزء عم للأطفال", AuthorName = "سلمان العتيبي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "تحفيظ جزء عم بطريقة مبسطة", Picture = "/images/manahj/15.jpg" },
             new Manhaj { ManahjID = 16, Name = "منهج القراءة الصحيحة", AuthorName = "أحمد البلوشي", NumberOfLessons = 20, TargetAudionce = "مبتدئين", Goals = "تصحيح القراءة وتحسينها", Picture = "/images/manahj/16.jpg" },
             new Manhaj { ManahjID = 17, Name = "تجويد الشباب", AuthorName = "خالد الغامدي", NumberOfLessons = 30, TargetAudionce = "متقدمين", Goals = "إتقان أحكام التجويد للشباب", Picture = "/images/manahj/17.jpg" },
             new Manhaj { ManahjID = 18, Name = "حفظ جزء الربع للأطفال", AuthorName = "سعيد القرشي", NumberOfLessons = 14, TargetAudionce = "أطفال", Goals = "حفظ أجزاء قصيرة بسهولة", Picture = "/images/manahj/18.jpg" },
             new Manhaj { ManahjID = 19, Name = "التحفيظ المرح", AuthorName = "محمد السالمي", NumberOfLessons = 18, TargetAudionce = "أطفال", Goals = "حفظ القرآن بطريقة ممتعة", Picture = "/images/manahj/19.jpg" },
             new Manhaj { ManahjID = 20, Name = "منهج الحفظ المتقدم", AuthorName = "عبدالله الفيفي", NumberOfLessons = 35, TargetAudionce = "متقدمين", Goals = "تقوية الحفظ للطلاب الكبار", Picture = "/images/manahj/20.jpg" },
             new Manhaj { ManahjID = 21, Name = "حفظ جزء عم للمبتدئين", AuthorName = "سالم العتيبي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "حفظ جزء عم للمبتدئين", Picture = "/images/manahj/21.jpg" },
             new Manhaj { ManahjID = 22, Name = "التفسير للأطفال", AuthorName = "أحمد الغامدي", NumberOfLessons = 20, TargetAudionce = "أطفال", Goals = "فهم الآيات بطريقة سهلة", Picture = "/images/manahj/22.jpg" },
             new Manhaj { ManahjID = 23, Name = "التجويد للأطفال", AuthorName = "محمد العمري", NumberOfLessons = 15, TargetAudionce = "أطفال", Goals = "تعليم التجويد بطريقة ممتعة", Picture = "/images/manahj/23.jpg" },
             new Manhaj { ManahjID = 24, Name = "منهج الحفظ السريع", AuthorName = "خالد الزهراني", NumberOfLessons = 25, TargetAudionce = "متقدمين", Goals = "تقنيات الحفظ السريع", Picture = "/images/manahj/24.jpg" },
             new Manhaj { ManahjID = 25, Name = "دروس الحفظ اليومية", AuthorName = "سعيد الحربي", NumberOfLessons = 20, TargetAudionce = "جميع الفئات", Goals = "تنظيم حفظ يومي فعال", Picture = "/images/manahj/25.jpg" },
             new Manhaj { ManahjID = 26, Name = "منهج التجويد للأطفال", AuthorName = "عبدالله العسيري", NumberOfLessons = 30, TargetAudionce = "أطفال", Goals = "تحسين القراءة للأطفال", Picture = "/images/manahj/26.jpg" },
             new Manhaj { ManahjID = 27, Name = "حفظ جزء تبارك للمبتدئين", AuthorName = "أحمد السالمي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "تقسيم الحفظ بطريقة سهلة", Picture = "/images/manahj/27.jpg" },
             new Manhaj { ManahjID = 28, Name = "التفسير المبسط للشباب", AuthorName = "سلمان القحطاني", NumberOfLessons = 28, TargetAudionce = "شباب", Goals = "فهم معاني القرآن بسهولة", Picture = "/images/manahj/28.jpg" },
             new Manhaj { ManahjID = 29, Name = "منهج القراءة المتقنة", AuthorName = "محمد الحمادي", NumberOfLessons = 22, TargetAudionce = "مبتدئين", Goals = "تحسين مخارج الحروف", Picture = "/images/manahj/29.jpg" },
             new Manhaj { ManahjID = 30, Name = "الحفظ المرح للأطفال", AuthorName = "سعيد البلوشي", NumberOfLessons = 18, TargetAudionce = "أطفال", Goals = "تعليم الحفظ بطريقة ممتعة", Picture = "/images/manahj/30.jpg" },
             new Manhaj { ManahjID = 31, Name = "منهج التجويد المتقدم", AuthorName = "خالد العتيبي", NumberOfLessons = 35, TargetAudionce = "متقدمين", Goals = "إتقان أحكام التجويد", Picture = "/images/manahj/31.jpg" },
             new Manhaj { ManahjID = 32, Name = "حفظ جزء الربع المتدرج", AuthorName = "أحمد الزهراني", NumberOfLessons = 14, TargetAudionce = "أطفال", Goals = "تقسيم الجزء لسهولة الحفظ", Picture = "/images/manahj/32.jpg" },
             new Manhaj { ManahjID = 33, Name = "منهج الحفظ اليومي", AuthorName = "سعيد الحربي", NumberOfLessons = 20, TargetAudionce = "جميع الفئات", Goals = "تنظيم الحفظ يومياً", Picture = "/images/manahj/33.jpg" },
             new Manhaj { ManahjID = 34, Name = "التفسير السهل للأطفال", AuthorName = "عبدالله القحطاني", NumberOfLessons = 25, TargetAudionce = "أطفال", Goals = "فهم الآيات بسهولة", Picture = "/images/manahj/34.jpg" },
             new Manhaj { ManahjID = 35, Name = "حفظ جزء عم السريع", AuthorName = "محمد السالمي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "حفظ جزء عم بسرعة", Picture = "/images/manahj/35.jpg" },
             new Manhaj { ManahjID = 36, Name = "منهج التجويد للأطفال المتقدمين", AuthorName = "خالد العمري", NumberOfLessons = 30, TargetAudionce = "متقدمين", Goals = "تجويد الأطفال بشكل متقن", Picture = "/images/manahj/36.jpg" },
             new Manhaj { ManahjID = 37, Name = "حفظ جزء تبارك اليومي", AuthorName = "أحمد البلوشي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "تقسيم الحفظ اليومي", Picture = "/images/manahj/37.jpg" },
             new Manhaj { ManahjID = 38, Name = "التحفيظ العملي للشباب", AuthorName = "سعيد القرشي", NumberOfLessons = 28, TargetAudionce = "شباب", Goals = "تقنيات الحفظ للشباب", Picture = "/images/manahj/38.jpg" },
             new Manhaj { ManahjID = 39, Name = "منهج الحفظ التفاعلي", AuthorName = "محمد الغامدي", NumberOfLessons = 20, TargetAudionce = "جميع الفئات", Goals = "حفظ القرآن بطريقة تفاعلية", Picture = "/images/manahj/39.jpg" },
             new Manhaj { ManahjID = 40, Name = "حفظ جزء عم للأطفال الصغار", AuthorName = "خالد السلمي", NumberOfLessons = 10, TargetAudionce = "أطفال", Goals = "تعليم الأطفال الصغار حفظ جزء عم", Picture = "/images/manahj/40.jpg" },
             new Manhaj { ManahjID = 41, Name = "التفسير المبسط للصغار", AuthorName = "سالم القحطاني", NumberOfLessons = 25, TargetAudionce = "أطفال", Goals = "تفسير الآيات بطريقة سهلة للصغار", Picture = "/images/manahj/41.jpg" },
             new Manhaj { ManahjID = 42, Name = "حفظ جزء تبارك للصغار", AuthorName = "أحمد العمري", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "تقسيم الحفظ بطريقة مبسطة للصغار", Picture = "/images/manahj/42.jpg" },
             new Manhaj { ManahjID = 43, Name = "التجويد العملي", AuthorName = "سعيد الزهراني", NumberOfLessons = 30, TargetAudionce = "متقدمين", Goals = "إتقان التجويد عملياً", Picture = "/images/manahj/43.jpg" },
             new Manhaj { ManahjID = 44, Name = "حفظ جزء الربع للصغار", AuthorName = "محمد البلوشي", NumberOfLessons = 14, TargetAudionce = "أطفال", Goals = "تقسيم الجزء لتسهيل الحفظ", Picture = "/images/manahj/44.jpg" },
             new Manhaj { ManahjID = 45, Name = "منهج الحفظ المرح", AuthorName = "خالد العتيبي", NumberOfLessons = 18, TargetAudionce = "أطفال", Goals = "الحفظ بطريقة ممتعة", Picture = "/images/manahj/45.jpg" },
             new Manhaj { ManahjID = 46, Name = "منهج القراءة الصحيحة للصغار", AuthorName = "سعيد القرشي", NumberOfLessons = 20, TargetAudionce = "أطفال", Goals = "تحسين القراءة للصغار", Picture = "/images/manahj/46.jpg" },
             new Manhaj { ManahjID = 47, Name = "حفظ جزء عم المتدرج", AuthorName = "محمد السالمي", NumberOfLessons = 12, TargetAudionce = "أطفال", Goals = "تقسيم الحفظ تدريجياً", Picture = "/images/manahj/47.jpg" },
             new Manhaj { ManahjID = 48, Name = "منهج التجويد المتقن", AuthorName = "خالد العمري", NumberOfLessons = 35, TargetAudionce = "متقدمين", Goals = "إتقان أحكام التجويد", Picture = "/images/manahj/48.jpg" },
             new Manhaj { ManahjID = 49, Name = "الحفظ اليومي التفاعلي", AuthorName = "أحمد البلوشي", NumberOfLessons = 20, TargetAudionce = "جميع الفئات", Goals = "الحفظ اليومي بطريقة ممتعة", Picture = "/images/manahj/49.jpg" },
             new Manhaj { ManahjID = 50, Name = "منهج الحفظ النهائي", AuthorName = "سعيد الحربي", NumberOfLessons = 35, TargetAudionce = "متقدمين", Goals = "تحفيظ القرآن كاملاً", Picture = "/images/manahj/50.jpg" }
         );

        }
    }
}
