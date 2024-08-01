using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Setting
{
    public int Id { get; set; }

    public string? CompanyName { get; set; }

    public string? UrlLink { get; set; }

    public bool? State { get; set; }
}
