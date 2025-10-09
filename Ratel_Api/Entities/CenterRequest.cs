using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public class CenterRequest
{
    public int Id { get; set; }


    [Required]
    [MaxLength(50)]
    public string CenterName { get; set; } = string.Empty;


    [MaxLength(1000)]
    public string? LogoUrl { get; set; }

    [MaxLength(500)]
    public string? BrandColors { get; set; }


    public string? Overview { get; set; }

    [MaxLength(50)]
    public string? PhoneNumber { get; set; }

    [MaxLength(250)]
    public string? Email { get; set; }



    public enum CenterRequestStatus : byte
    {
        Pending = 0,
        Contacted = 1,
        Approved = 2,
        Rejected = 3,
        InstanceCreated = 4
    }
    [Required]
    public CenterRequestStatus Status { get; set; } = CenterRequestStatus.Pending;



    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
