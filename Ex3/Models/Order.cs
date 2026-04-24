using System;
using System.Collections.Generic;

namespace Ex3.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public DateTime? OrderDate { get; set; }

    public int AgentId { get; set; }

    public int? UserId { get; set; }

    public virtual Agent Agent { get; set; } = null!;

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual User? User { get; set; }
}
