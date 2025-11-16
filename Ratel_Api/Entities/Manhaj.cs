using Ratel_Api.Dto.Manahj;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ratel_Api.Entities;

public  class Manhaj
{
    public int ManahjID { get; set; }

    public string Name { get; set; }

    public string? Picture { get; set; }

    public string AuthorName { get; set; }

    public int NumberOfLessons { get; set; }

    public string? PdfFilePath { get; set; }

    public string TargetAudionce { get; set; }

    public string Goals { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }


    public virtual ICollection<HalaqaManhaj> HalaqaManhajs { get; set; } = new List<HalaqaManhaj>();
    public ICollection<Exam>? exams { get; set; }

    public static Manhaj Create(AddManhajDto dto)
    {
        return new Manhaj
        {
            Name = dto.Name,
            AuthorName = dto.AuthorName,
            TargetAudionce = dto.TargetAudionce,
            NumberOfLessons = dto.NumberOfLessons,
            Goals = dto.Goals,

        };
    }
}
