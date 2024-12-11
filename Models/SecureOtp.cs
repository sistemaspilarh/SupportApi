using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class SecureOtp
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public string? Code { get; set; }

    public DateTime? DueDate { get; set; }
}
