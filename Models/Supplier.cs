using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Supplier
{
    public int SupplierId { get; set; }

    public int UserId { get; set; }

    public string? CompanyName { get; set; }

    public string? CommercialLicense { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual User1 User { get; set; } = null!;
}
