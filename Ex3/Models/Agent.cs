using System;
using System.Collections.Generic;

namespace Ex3.Models;

public partial class Agent
{
    public int AgenId { get; set; }

    public string AgentName { get; set; } = null!;

    public string? Address { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
