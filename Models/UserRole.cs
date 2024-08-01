using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class UserRole
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int RoleId { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedUser { get; set; }

    public virtual User? CreatedUserNavigation { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual User? UpdatedUserNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
