using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Shared.Entities;

public partial class Person
{
    public int Id { get; set; }

    [MaxLength(200)]
    public string FullName { get; set; }

    [Phone]
    public string PhoneNumber { get; set; }

    public string Address { get; set; }

    public DateTime? BirthDate { get; set; }
    public Teacher? Teacher { get; set; }


}
