using Microsoft.EntityFrameworkCore;
using Ratel_Api.Data;
using Ratel_Api.Dto.DailyReviews;
using Ratel_Api.Interfaces;
using System;

namespace Ratel_Api.Helpers
{
    namespace Ratel_Api.Helpers
    {

       
        public static class EvaluationHelper
        {
            


            public static async Task<decimal> GetBaseScoreAsync(ApplicationDbContext context, string settingKey, CancellationToken ct)
            {
                var baseScoreSetting = await context.CenterSettings
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.SettingName == settingKey, ct);

                return baseScoreSetting != null ? Convert.ToDecimal(baseScoreSetting.Value) : 100m;
            }

            public static async Task<decimal> CalculatePenaltyAsync<TMistakeDto>(
                    ApplicationDbContext context,
                    IEnumerable<TMistakeDto> mistakes,
                    CancellationToken ct = default)
                    where TMistakeDto : IMistakeDto
            {
                var mistakeTypeIds = mistakes.Select(m => m.MistakeTypeId).ToHashSet();
                var mistakeTypes = await context.MistakeTypes
                    .Where(mt => mistakeTypeIds.Contains(mt.Id))
                    .ToDictionaryAsync(mt => mt.Id, ct);

                decimal penalty = 0m;

                foreach (var m in mistakes)
                {
                    if (!mistakeTypes.TryGetValue(m.MistakeTypeId, out var mt))
                        throw new InvalidOperationException($"MistakeType {m.MistakeTypeId} not found");

                    penalty += m.MistakeCount * mt.Degree;
                }

                return penalty;
            }
    

            public static async Task<(int AppreciationId, string? AppreciationName)> GetAppreciationAsync(ApplicationDbContext context, decimal finalScore, CancellationToken ct)
            {
                var app = await context.AppreciationAndGrades
                    .Include(a => a.Appreciation)
                    .Where(a => a.MinimumScore <= finalScore && a.MaximumScore >= finalScore)
                    .FirstOrDefaultAsync(ct);

                return (app.AppreciationID, app.Appreciation.AppreciationName);
            }
        }
    }

}
