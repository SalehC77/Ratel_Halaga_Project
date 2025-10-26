namespace Ratel_Api.Dto.ExamType
{
    public class GetExamTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Degree { get; set; }
    }
}
