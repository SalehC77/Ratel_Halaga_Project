using Ratel_Api.Dto.Students;

namespace Ratel_Api.Entities;

public partial class Parent
{
    public int Id { get; set; }

    public string Name { get; set; }
    public string? WhatsUpNumber { get; set; }
    public string? PhoneNumber { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public static Parent Create(NewParentDto dto)
    {
        return new Parent
        {
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber

        };
    }
}
