namespace Ratel_Api.Shared.Entities;

public partial class ExamType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<Exam>? exams { get; set; }

}
