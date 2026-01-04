using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Admin
{
    public int AdminId { get; set; }

    public int UserId { get; set; }

    public virtual User1 User { get; set; } = null!;
}
