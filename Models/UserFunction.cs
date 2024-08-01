using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class UserFunction
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? FunctionId { get; set; }

    public bool? State { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedUser { get; set; }

    public virtual User? CreatedUserNavigation { get; set; }

    public virtual Function? Function { get; set; }

    public virtual User? User { get; set; }
}
