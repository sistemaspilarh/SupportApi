using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class SupportCategoryRoleAccess
{
    public int Id { get; set; }

    public int RoleId { get; set; }

    public int CategoryId { get; set; }

    public int SubCategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Role Role { get; set; } = null!;

    public virtual Category SubCategory { get; set; } = null!;
}
