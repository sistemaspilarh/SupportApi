using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class FunctionCategory
{
    public int Id { get; set; }

    public int FunctionId { get; set; }

    public int CategoryId { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual Function Function { get; set; } = null!;
}
