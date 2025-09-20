using System;
using System.Collections.Generic;

namespace Ratel_Api.Entities;

public partial class Parent
{
    public int ParentId { get; set; }

    public string? Name { get; set; }

    public string? WhatsUpNumber { get; set; }

    public string? PhoneNumber { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
