using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class Rating
{
    public int RatingId { get; set; }

    public int OrderId { get; set; }

    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    public int? RatingValue { get; set; }

    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual User1 FromUser { get; set; } = null!;

    public virtual Order Order { get; set; } = null!;

    public virtual User1 ToUser { get; set; } = null!;
}
