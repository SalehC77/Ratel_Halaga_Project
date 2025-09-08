namespace Ratel_Api.Dto.Manahj
{
    public class AddManhajDto
    {
        public string Name { get; set; }
        public string AuthorName { get; set; }
        public string TargetAudionce { get; set; }
        public int? NumberOfLessons { get; set; }
        public string Goals { get; set; }
        public IFormFile PdfFile { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
