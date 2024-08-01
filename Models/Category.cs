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

    public DateTime? CreatedAt { get; set; }

    public int? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedUser { get; set; }

    public virtual User? CreatedUserNavigation { get; set; }

    public virtual ICollection<FunctionCategory> FunctionCategories { get; set; } = new List<FunctionCategory>();

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();

    public virtual Category? Parent { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual User? UpdatedUserNavigation { get; set; }
}
