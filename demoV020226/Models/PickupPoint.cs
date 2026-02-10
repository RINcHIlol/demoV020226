using System;
using System.Collections.Generic;

namespace demoV020226.Models;

public partial class PickupPoint
{
    public int PickupPointId { get; set; }

    public int PickupPointIndex { get; set; }

    public string PickupPointAddress { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
