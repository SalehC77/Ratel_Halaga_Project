namespace Ratel_Api.Dto.Manahj
{
    public class UpdateManhajDto : AddManhajDto
    {
        public int ManhajId { get; set; }
        public IFormFile PdfFile { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
