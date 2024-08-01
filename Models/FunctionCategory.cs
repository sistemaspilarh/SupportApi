using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class FunctionCategory
{
    public int Id { get; set; }

    public int? FunctionId { get; set; }

    public int? CategoryId { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedUser { get; set; }

    public virtual Category? Category { get; set; }

    public virtual User? CreatedUserNavigation { get; set; }

    public virtual Function? Function { get; set; }

    public virtual User? UpdatedUserNavigation { get; set; }
}
