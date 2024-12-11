using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class VerifyPhone
{
    public int Id { get; set; }

    public string? Phone { get; set; }

    public int? Code { get; set; }

    public DateTime? DueDate { get; set; }
}
