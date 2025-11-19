using Ratel_Api.Dto.Halaga;

namespace Ratel_Api.Helpers.EnumConverter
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
