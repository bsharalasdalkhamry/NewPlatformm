using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int ClientId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Client Client { get; set; } = null!;
}
