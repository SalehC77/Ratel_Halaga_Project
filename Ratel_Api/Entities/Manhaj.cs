using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities
{
    public partial class Manhaj
    {
        public Manhaj()
        {
            HalaqaManhajs = new HashSet<HalaqaManhaj>();
        }

        public int ManhajId { get; set; }
        public string? Name { get; set; }
        public string? Picture { get; set; }
        public string? AuthorName { get; set; }

        public string? ImagePath { get; set; } 
        public string? TargetAudionce { get; set; }
        public int? NumberOfLessons { get; set; }
        public string? Goals { get; set; }
        public string? PdfFilePath { get; set; }

        public virtual ICollection<HalaqaManhaj> HalaqaManhajs { get; set; }
    }
}
