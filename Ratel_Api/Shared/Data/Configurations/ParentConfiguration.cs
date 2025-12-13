using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ratel_Api.Shared.Entities;

namespace Ratel_Api.Shared.Data.Configurations
{
    public class ParentConfiguration : IEntityTypeConfiguration<Parent>
    {
        public void Configure(EntityTypeBuilder<Parent> builder)
        {
            builder.ToTable("Parents");


            builder.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(true);

            builder.Property(e => e.PhoneNumber)
                .HasMaxLength(20)
                .IsUnicode(false);

            // Seed data
            builder.HasData(
                new Parent { Id = 1, Name = "ÃÍãÏ Úáí ãÍãÏ", WhatsUpNumber = "0531123456", PhoneNumber = "310111" },
                new Parent { Id = 2, Name = "ãÍãÏ ÚãÑ ÚÈÏÇááå", WhatsUpNumber = "0531135801", PhoneNumber = "310222" },
                new Parent { Id = 3, Name = "íæÓİ ÎÇáÏ íæÓİ", WhatsUpNumber = "0531148146", PhoneNumber = "310333" },
                new Parent { Id = 4, Name = "ÚÈÏÇááå ÓÚíÏ ÅÈÑÇåíã", WhatsUpNumber = "0531160491", PhoneNumber = "310444" },
                new Parent { Id = 5, Name = "ÚãÑ ÍÓä ÅÓãÇÚíá", WhatsUpNumber = "0531172836", PhoneNumber = "310555" },
                new Parent { Id = 6, Name = "Úáí ÍÓíä ÃÍãÏ", WhatsUpNumber = "0531185181", PhoneNumber = "310666" },
                new Parent { Id = 7, Name = "ÎÇáÏ ãÍãæÏ ãÍãÏ", WhatsUpNumber = "0531197526", PhoneNumber = "310777" },
                new Parent { Id = 8, Name = "ÓÚíÏ ÓÇãí ÚãÑ", WhatsUpNumber = "0531209871", PhoneNumber = "310888" },
                new Parent { Id = 9, Name = "ÅÈÑÇåíã ÃäæÑ ÚÈÏÇááå", WhatsUpNumber = "0531222216", PhoneNumber = "310999" },
                new Parent { Id = 10, Name = "ÅÓãÇÚíá íÇÓÑ íæÓİ", WhatsUpNumber = "0531234561", PhoneNumber = "311110" },
                new Parent { Id = 11, Name = "ÃÈæ áíáì ÎÇáÏ ÅÈÑÇåíã", WhatsUpNumber = "0531246906", PhoneNumber = "311221" },
                new Parent { Id = 12, Name = "ÃÈæ äæÑ ÓÚíÏ ÅÓãÇÚíá", WhatsUpNumber = "0531259251", PhoneNumber = "311332" },
                new Parent { Id = 13, Name = "ÃÈæ åÏì ÍÓä ÃÍãÏ", WhatsUpNumber = "0531271596", PhoneNumber = "311443" },
                new Parent { Id = 14, Name = "ÃÈæ ãäì ÍÓíä ãÍãÏ", WhatsUpNumber = "0531283941", PhoneNumber = "311554" },
                new Parent { Id = 15, Name = "ÃÈæ ÓÇÑÉ ãÍãæÏ ÚãÑ", WhatsUpNumber = "0531296286", PhoneNumber = "311665" },
                new Parent { Id = 16, Name = "ÃÈæ Ñíã ÓÇãí ÚÈÏÇááå", WhatsUpNumber = "0531308631", PhoneNumber = "311776" },
                new Parent { Id = 17, Name = "ÃÈæ ÂíÉ ÃäæÑ íæÓİ", WhatsUpNumber = "0531320976", PhoneNumber = "311887" },
                new Parent { Id = 18, Name = "ÃÈæ İÇØãÉ íÇÓÑ ÅÈÑÇåíã", WhatsUpNumber = "0531333321", PhoneNumber = "311998" },
                new Parent { Id = 19, Name = "ÃÈæ ÒíäÈ ßÑíã ÅÓãÇÚíá", WhatsUpNumber = "0531345666", PhoneNumber = "312109" },
                new Parent { Id = 20, Name = "ÃÈæ ãÑíã äÈíá ÃÍãÏ", WhatsUpNumber = "0531358011", PhoneNumber = "312220" },
                new Parent { Id = 21, Name = "ÃÍãÏ Úáí ãÍãÏ", WhatsUpNumber = "0531370356", PhoneNumber = "312331" },
                new Parent { Id = 22, Name = "ãÍãÏ ÚãÑ ÚÈÏÇááå", WhatsUpNumber = "0531382701", PhoneNumber = "312442" },
                new Parent { Id = 23, Name = "íæÓİ ÎÇáÏ íæÓİ", WhatsUpNumber = "0531395046", PhoneNumber = "312553" },
                new Parent { Id = 24, Name = "ÚÈÏÇááå ÓÚíÏ ÅÈÑÇåíã", WhatsUpNumber = "0531407391", PhoneNumber = "312664" },
                new Parent { Id = 25, Name = "ÚãÑ ÍÓä ÅÓãÇÚíá", WhatsUpNumber = "0531419736", PhoneNumber = "312775" },
                new Parent { Id = 26, Name = "Úáí ÍÓíä ÃÍãÏ", WhatsUpNumber = "0531432081", PhoneNumber = "312886" },
                new Parent { Id = 27, Name = "ÎÇáÏ ãÍãæÏ ãÍãÏ", WhatsUpNumber = "0531444426", PhoneNumber = "312997" },
                new Parent { Id = 28, Name = "ÓÚíÏ ÓÇãí ÚãÑ", WhatsUpNumber = "0531456771", PhoneNumber = "313108" },
                new Parent { Id = 29, Name = "ÅÈÑÇåíã ÃäæÑ ÚÈÏÇááå", WhatsUpNumber = "0531469116", PhoneNumber = "313219" },
                new Parent { Id = 30, Name = "ÅÓãÇÚíá íÇÓÑ íæÓİ", WhatsUpNumber = "0531481461", PhoneNumber = "313330" },
                new Parent { Id = 31, Name = "ÃÈæ áíáì ÎÇáÏ ÅÈÑÇåíã", WhatsUpNumber = "0531493806", PhoneNumber = "313441" },
                new Parent { Id = 32, Name = "ÃÈæ äæÑ ÓÚíÏ ÅÓãÇÚíá", WhatsUpNumber = "0531506151", PhoneNumber = "313552" },
                new Parent { Id = 33, Name = "ÃÈæ åÏì ÍÓä ÃÍãÏ", WhatsUpNumber = "0531518496", PhoneNumber = "313663" },
                new Parent { Id = 34, Name = "ÃÈæ ãäì ÍÓíä ãÍãÏ", WhatsUpNumber = "0531530841", PhoneNumber = "313774" },
                new Parent { Id = 35, Name = "ÃÈæ ÓÇÑÉ ãÍãæÏ ÚãÑ", WhatsUpNumber = "0531543186", PhoneNumber = "313885" },
                new Parent { Id = 36, Name = "ÃÈæ Ñíã ÓÇãí ÚÈÏÇááå", WhatsUpNumber = "0531555531", PhoneNumber = "313996" },
                new Parent { Id = 37, Name = "ÃÈæ ÂíÉ ÃäæÑ íæÓİ", WhatsUpNumber = "0531567876", PhoneNumber = "314107" },
                new Parent { Id = 38, Name = "ÃÈæ İÇØãÉ íÇÓÑ ÅÈÑÇåíã", WhatsUpNumber = "0531580221", PhoneNumber = "314218" },
                new Parent { Id = 39, Name = "ÃÈæ ÒíäÈ ßÑíã ÅÓãÇÚíá", WhatsUpNumber = "0531592566", PhoneNumber = "314329" },
                new Parent { Id = 40, Name = "ÃÈæ ãÑíã äÈíá ÃÍãÏ", WhatsUpNumber = "0531604911", PhoneNumber = "314440" },
                new Parent { Id = 41, Name = "ÃÍãÏ Úáí ãÍãÏ", WhatsUpNumber = "0531617256", PhoneNumber = "314551" },
                new Parent { Id = 42, Name = "ãÍãÏ ÚãÑ ÚÈÏÇááå", WhatsUpNumber = "0531629601", PhoneNumber = "314662" },
                new Parent { Id = 43, Name = "íæÓİ ÎÇáÏ íæÓİ", WhatsUpNumber = "0531641946", PhoneNumber = "314773" },
                new Parent { Id = 44, Name = "ÚÈÏÇááå ÓÚíÏ ÅÈÑÇåíã", WhatsUpNumber = "0531654291", PhoneNumber = "314884" },
                new Parent { Id = 45, Name = "ÚãÑ ÍÓä ÅÓãÇÚíá", WhatsUpNumber = "0531666636", PhoneNumber = "314995" },
                new Parent { Id = 46, Name = "Úáí ÍÓíä ÃÍãÏ", WhatsUpNumber = "0531678981", PhoneNumber = "315106" },
                new Parent { Id = 47, Name = "ÎÇáÏ ãÍãæÏ ãÍãÏ", WhatsUpNumber = "0531691326", PhoneNumber = "315217" },
                new Parent { Id = 48, Name = "ÓÚíÏ ÓÇãí ÚãÑ", WhatsUpNumber = "0531703671", PhoneNumber = "315328" },
                new Parent { Id = 49, Name = "ÅÈÑÇåíã ÃäæÑ ÚÈÏÇááå", WhatsUpNumber = "0531716016", PhoneNumber = "315439" },
                new Parent { Id = 50, Name = "ÅÓãÇÚíá íÇÓÑ íæÓİ", WhatsUpNumber = "0531728361", PhoneNumber = "315550" },
                new Parent { Id = 51, Name = "ÃÈæ áíáì ÎÇáÏ ÅÈÑÇåíã", WhatsUpNumber = "0531740706", PhoneNumber = "315661" },
                new Parent { Id = 52, Name = "ÃÈæ äæÑ ÓÚíÏ ÅÓãÇÚíá", WhatsUpNumber = "0531753051", PhoneNumber = "315772" },
                new Parent { Id = 53, Name = "ÃÈæ åÏì ÍÓä ÃÍãÏ", WhatsUpNumber = "0531765396", PhoneNumber = "315883" },
                new Parent { Id = 54, Name = "ÃÈæ ãäì ÍÓíä ãÍãÏ", WhatsUpNumber = "0531777741", PhoneNumber = "315994" },
                new Parent { Id = 55, Name = "ÃÈæ ÓÇÑÉ ãÍãæÏ ÚãÑ", WhatsUpNumber = "0531790086", PhoneNumber = "316105" },
                new Parent { Id = 56, Name = "ÃÈæ Ñíã ÓÇãí ÚÈÏÇááå", WhatsUpNumber = "0531802431", PhoneNumber = "316216" },
                new Parent { Id = 57, Name = "ÃÈæ ÂíÉ ÃäæÑ íæÓİ", WhatsUpNumber = "0531814776", PhoneNumber = "316327" },
                new Parent { Id = 58, Name = "ÃÈæ İÇØãÉ íÇÓÑ ÅÈÑÇåíã", WhatsUpNumber = "0531827121", PhoneNumber = "316438" },
                new Parent { Id = 59, Name = "ÃÈæ ÒíäÈ ßÑíã ÅÓãÇÚíá", WhatsUpNumber = "0531839466", PhoneNumber = "316549" },
                new Parent { Id = 60, Name = "ÃÈæ ãÑíã äÈíá ÃÍãÏ", WhatsUpNumber = "0531851811", PhoneNumber = "316660" },
                new Parent { Id = 61, Name = "ÃÍãÏ Úáí ãÍãÏ", WhatsUpNumber = "0531864156", PhoneNumber = "316771" },
                new Parent { Id = 62, Name = "ãÍãÏ ÚãÑ ÚÈÏÇááå", WhatsUpNumber = "0531876501", PhoneNumber = "316882" },
                new Parent { Id = 63, Name = "íæÓİ ÎÇáÏ íæÓİ", WhatsUpNumber = "0531888846", PhoneNumber = "316993" },
                new Parent { Id = 64, Name = "ÚÈÏÇááå ÓÚíÏ ÅÈÑÇåíã", WhatsUpNumber = "0531901191", PhoneNumber = "317104" },
                new Parent { Id = 65, Name = "ÚãÑ ÍÓä ÅÓãÇÚíá", WhatsUpNumber = "0531913536", PhoneNumber = "317215" },
                new Parent { Id = 66, Name = "Úáí ÍÓíä ÃÍãÏ", WhatsUpNumber = "0531925881", PhoneNumber = "317326" },
                new Parent { Id = 67, Name = "ÎÇáÏ ãÍãæÏ ãÍãÏ", WhatsUpNumber = "0531938226", PhoneNumber = "317437" },
                new Parent { Id = 68, Name = "ÓÚíÏ ÓÇãí ÚãÑ", WhatsUpNumber = "0531950571", PhoneNumber = "317548" },
                new Parent { Id = 69, Name = "ÅÈÑÇåíã ÃäæÑ ÚÈÏÇááå", WhatsUpNumber = "0531962916", PhoneNumber = "317659" },
                new Parent { Id = 70, Name = "ÅÓãÇÚíá íÇÓÑ íæÓİ", WhatsUpNumber = "0531975261", PhoneNumber = "317770" },
                new Parent { Id = 71, Name = "ÃÈæ áíáì ÎÇáÏ ÅÈÑÇåíã", WhatsUpNumber = "0531987606", PhoneNumber = "317881" },
                new Parent { Id = 72, Name = "ÃÈæ äæÑ ÓÚíÏ ÅÓãÇÚíá", WhatsUpNumber = "0531999951", PhoneNumber = "317992" },
                new Parent { Id = 73, Name = "ÃÈæ åÏì ÍÓä ÃÍãÏ", WhatsUpNumber = "0532012296", PhoneNumber = "318103" },
                new Parent { Id = 74, Name = "ÃÈæ ãäì ÍÓíä ãÍãÏ", WhatsUpNumber = "0532024641", PhoneNumber = "318214" },
                new Parent { Id = 75, Name = "ÃÈæ ÓÇÑÉ ãÍãæÏ ÚãÑ", WhatsUpNumber = "0532036986", PhoneNumber = "318325" },
                new Parent { Id = 76, Name = "ÃÈæ Ñíã ÓÇãí ÚÈÏÇááå", WhatsUpNumber = "0532049331", PhoneNumber = "318436" },
                new Parent { Id = 77, Name = "ÃÈæ ÂíÉ ÃäæÑ íæÓİ", WhatsUpNumber = "0532061676", PhoneNumber = "318547" },
                new Parent { Id = 78, Name = "ÃÈæ İÇØãÉ íÇÓÑ ÅÈÑÇåíã", WhatsUpNumber = "0532074021", PhoneNumber = "318658" },
                new Parent { Id = 79, Name = "ÃÈæ ÒíäÈ ßÑíã ÅÓãÇÚíá", WhatsUpNumber = "0532086366", PhoneNumber = "318769" },
                new Parent { Id = 80, Name = "ÃÈæ ãÑíã äÈíá ÃÍãÏ", WhatsUpNumber = "0532098711", PhoneNumber = "318880" },
                new Parent { Id = 81, Name = "ÃÍãÏ Úáí ãÍãÏ", WhatsUpNumber = "0532111056", PhoneNumber = "318991" },
                new Parent { Id = 82, Name = "ãÍãÏ ÚãÑ ÚÈÏÇááå", WhatsUpNumber = "0532123401", PhoneNumber = "319102" },
                new Parent { Id = 83, Name = "íæÓİ ÎÇáÏ íæÓİ", WhatsUpNumber = "0532135746", PhoneNumber = "319213" },
                new Parent { Id = 84, Name = "ÚÈÏÇááå ÓÚíÏ ÅÈÑÇåíã", WhatsUpNumber = "0532148091", PhoneNumber = "319324" },
                new Parent { Id = 85, Name = "ÚãÑ ÍÓä ÅÓãÇÚíá", WhatsUpNumber = "0532160436", PhoneNumber = "319435" },
                new Parent { Id = 86, Name = "Úáí ÍÓíä ÃÍãÏ", WhatsUpNumber = "0532172781", PhoneNumber = "319546" },
                new Parent { Id = 87, Name = "ÎÇáÏ ãÍãæÏ ãÍãÏ", WhatsUpNumber = "0532185126", PhoneNumber = "319657" },
                new Parent { Id = 88, Name = "ÓÚíÏ ÓÇãí ÚãÑ", WhatsUpNumber = "0532197471", PhoneNumber = "319768" },
                new Parent { Id = 89, Name = "ÅÈÑÇåíã ÃäæÑ ÚÈÏÇááå", WhatsUpNumber = "0532209816", PhoneNumber = "319879" },
                new Parent { Id = 90, Name = "ÅÓãÇÚíá íÇÓÑ íæÓİ", WhatsUpNumber = "0532222161", PhoneNumber = "319990" },
                new Parent { Id = 91, Name = "ÃÈæ áíáì ÎÇáÏ ÅÈÑÇåíã", WhatsUpNumber = "0532234506", PhoneNumber = "320101" },
                new Parent { Id = 92, Name = "ÃÈæ äæÑ ÓÚíÏ ÅÓãÇÚíá", WhatsUpNumber = "0532246851", PhoneNumber = "320212" },
                new Parent { Id = 93, Name = "ÃÈæ åÏì ÍÓä ÃÍãÏ", WhatsUpNumber = "0532259196", PhoneNumber = "320323" },
                new Parent { Id = 94, Name = "ÃÈæ ãäì ÍÓíä ãÍãÏ", WhatsUpNumber = "0532271541", PhoneNumber = "320434" },
                new Parent { Id = 95, Name = "ÃÈæ ÓÇÑÉ ãÍãæÏ ÚãÑ", WhatsUpNumber = "0532283886", PhoneNumber = "320545" },
                new Parent { Id = 96, Name = "ÃÈæ Ñíã ÓÇãí ÚÈÏÇááå", WhatsUpNumber = "0532296231", PhoneNumber = "320656" },
                new Parent { Id = 97, Name = "ÃÈæ ÂíÉ ÃäæÑ íæÓİ", WhatsUpNumber = "0532308576", PhoneNumber = "320767" },
                new Parent { Id = 98, Name = "ÃÈæ İÇØãÉ íÇÓÑ ÅÈÑÇåíã", WhatsUpNumber = "0532320921", PhoneNumber = "320878" },
                new Parent { Id = 99, Name = "ÃÈæ ÒíäÈ ßÑíã ÅÓãÇÚíá", WhatsUpNumber = "0532333266", PhoneNumber = "320989" },
                new Parent { Id = 100, Name = "ÃÈæ ãÑíã äÈíá ÃÍãÏ", WhatsUpNumber = "0532345611", PhoneNumber = "321100" }
            );
        }
    }
   
}
