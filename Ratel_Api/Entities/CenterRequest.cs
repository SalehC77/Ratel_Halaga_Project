using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class CenterRequest
{
    public int Id { get; set; }

    public string CenterName { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string? BrandColors { get; set; }

    public string? Overview { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
