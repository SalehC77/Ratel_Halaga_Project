using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class LeaderboardCriterion
{
    public int Id { get; set; }

    public string RoleType { get; set; } = null!;

    public string Metric { get; set; } = null!;

    public decimal Weight { get; set; }
}
