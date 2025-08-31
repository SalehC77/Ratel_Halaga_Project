namespace Ratel_Api.Dto.Halaga
{
    public class AddHalaqaDto
    {
        public string Name { get; set; }
        public int TeacherId { get; set; }
        public string Period { get; set; }
        public List<int> SelectedPathIds { get; set; } = new List<int>();
        public List<int> SelectedManhajIds { get; set; } = new List<int>();
    }
}
