using Ratel_Api.Features.Halagas.HalagaDto;

namespace Ratel_Api.Shared.Helpers.EnumConverter
{
    public static class HalaqaStatusExtensions
    {
        public static string ToArabicName(this HalaqaStatus status)
        {
            return status switch
            {
                HalaqaStatus.Beginner => "مبتدئ",
                HalaqaStatus.Intermediate => "متوسط",
                HalaqaStatus.Advanced => "متقدم",
                _ => "غير معروف"
            };
        }
    }
}
