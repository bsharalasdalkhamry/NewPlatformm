using System;
using System.Collections.Generic;

namespace NewPlatform.Models;

public partial class User1
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string Usertype { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime RegistrationDate { get; set; }

    public virtual Admin? Admin { get; set; }

    public virtual Client? Client { get; set; }

    public virtual ICollection<Rating> RatingFromUsers { get; set; } = new List<Rating>();

    public virtual ICollection<Rating> RatingToUsers { get; set; } = new List<Rating>();

    public virtual Supplier? Supplier { get; set; }
}
