using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class UserDevice
{
    public int Id { get; set; }

    public string Email { get; set; } = null!;

    public string? DeviceToken { get; set; }
}
