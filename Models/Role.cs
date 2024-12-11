using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Role
{
    public int Id { get; set; }

    public string RolName { get; set; } = null!;

    public bool State { get; set; }

    public virtual ICollection<CategoryRoleAccess> CategoryRoleAccesses { get; set; } = new List<CategoryRoleAccess>();

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
