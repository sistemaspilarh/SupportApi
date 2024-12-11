using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Category
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string? CategoryName { get; set; }

    public string? Coments { get; set; }

    public bool? IsDelegate { get; set; }

    public bool? State { get; set; }

    public int? PriorityId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual ICollection<CategoryRoleAccess> CategoryRoleAccessCategories { get; set; } = new List<CategoryRoleAccess>();

    public virtual ICollection<CategoryRoleAccess> CategoryRoleAccessSubCategories { get; set; } = new List<CategoryRoleAccess>();

    public virtual ICollection<FunctionCategory> FunctionCategories { get; set; } = new List<FunctionCategory>();

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();

    public virtual Category? Parent { get; set; }

    public virtual PriorityLevel? Priority { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
