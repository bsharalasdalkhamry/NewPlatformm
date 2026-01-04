using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Client
{
    public int ClientId { get; set; }

    public int UserId { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User1 User { get; set; } = null!;
}
