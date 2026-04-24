using System;
using System.Collections.Generic;

namespace Ex3.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool? Lock { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
