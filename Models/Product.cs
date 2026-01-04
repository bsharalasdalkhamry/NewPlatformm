using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Product
{
    internal readonly object ImageUrl;

    public int ProductId { get; set; }

    public int SupplierId { get; set; }

    public string ProductName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public bool IsFeatured { get; set; }

    public DateTime CreatedAt { get; set; }

    public string ProductType { get; set; } = null!;

    public int ManufacturerId { get; set; }

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

    public virtual Supplier Supplier { get; set; } = null!;
}
