using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Function
{
    public int Id { get; set; }

    public int? ParentId { get; set; }

    public string FunctionName { get; set; } = null!;

    public string? Coments { get; set; }

    public bool State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual ICollection<FunctionCategory> FunctionCategories { get; set; } = new List<FunctionCategory>();

    public virtual ICollection<Function> InverseParent { get; set; } = new List<Function>();

    public virtual Function? Parent { get; set; }

    public virtual ICollection<UserFunction> UserFunctions { get; set; } = new List<UserFunction>();
}
