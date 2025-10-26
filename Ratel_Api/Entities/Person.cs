using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public partial class Person
{
    public int PersonId { get; set; }

    [MaxLength(200)]
    public string FullName { get; set; }

    [Phone]
    public string PhoneNumber { get; set; }

    public string Address { get; set; }

    public DateTime? BirthDate { get; set; }
    public int EmployeeId { get; set; }
    public  Employee? Employee { get; set; }
    public  List<Student> Students { get; set; }=new List<Student>();
    public List<Teacher> Teachers { get; set; } = new List<Teacher>();

}
