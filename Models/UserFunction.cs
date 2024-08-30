using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class UserFunction
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int FunctionId { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual Function Function { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
