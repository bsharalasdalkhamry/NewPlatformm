using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int ClientId { get; set; }

    public int SupplierId { get; set; }

    public string OrderStatus { get; set; } = null!;

    public string DeliveryAddress { get; set; } = null!;

    public DateTime DeliveryDate { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Client Client { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual Supplier Supplier { get; set; } = null!;
}
