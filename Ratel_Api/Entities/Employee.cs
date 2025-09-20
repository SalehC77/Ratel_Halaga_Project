using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? Job { get; set; }

    public string? Password { get; set; }

    public string? Education { get; set; }

    public string? Experience { get; set; }

    public string? Courses { get; set; }

    public virtual ICollection<AspNetUser> AspNetUsers { get; set; } = new List<AspNetUser>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
