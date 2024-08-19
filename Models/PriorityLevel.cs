using System;
using System.Collections.Generic;

namespace SupportApi.Models;

/// <summary>
/// priority level for categories
/// </summary>
public partial class PriorityLevel
{
    public int Id { get; set; }

    public string? PriorityName { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
