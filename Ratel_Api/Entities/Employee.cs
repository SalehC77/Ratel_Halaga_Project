using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Ratel_Api.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    [MaxLength(100)]
    public string JobTitle { get; set; }

    public string Education { get; set; }

    public string Experience { get; set; }

    public string Courses { get; set; }

    [MaxLength(10)]
    public string NationalId { get; set; }

    [MaxLength(50)]
    public string MaritalStatus { get; set; }

    [MaxLength(50)]
    public string MemorizationLevel { get; set; }

    [MaxLength(20)]
    public string PassportNumber { get; set; }

    public bool IsMojaz { get; set; } = false;

    public int PersonId { get; set; }
    public Person Person { get; set; }
    public string UserName { get; set; }
    public List<Teacher> Teachers { get; set; } = new List<Teacher>();
}