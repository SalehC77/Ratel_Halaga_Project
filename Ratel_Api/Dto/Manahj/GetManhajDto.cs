using Ratel_Api.Entities;
using System.Security.Cryptography.Pkcs;

namespace Ratel_Api.Dto.Manahj
{
    public class GetManhajDto
    {
        public int ManhajId { get; set; }
        public string Name { get; set; }
        public string AuthorName { get; set; }
        public int NumberOfLessons { get; set; }
        public string? PdfFilePath { get; set; }
        public string TargetAudionce { get; set; }
        public string Goals { get; set; }
        public string? ImageUrl { get; set; }

        public static T Create<T>(Manhaj manhaj) where T : GetManhajDto, new()
        {
            return new T
            {
                ManhajId = manhaj.ManahjID,
                Name = manhaj.Name,
                AuthorName = manhaj.AuthorName,
                NumberOfLessons = manhaj.NumberOfLessons,
                PdfFilePath = manhaj.PdfFilePath,
                ImageUrl = manhaj.ImageUrl,
                TargetAudionce = manhaj.TargetAudionce,
                Goals = manhaj.Goals
            };
        }

        public static GetManhajDto Create(Manhaj manhaj) => Create<GetManhajDto>(manhaj);


    }
}
