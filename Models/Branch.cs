using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Branch
{
    public int Id { get; set; }

    public string BranchName { get; set; } = null!;

    public string? ContactName { get; set; }

    public string? ContactPhone { get; set; }

    public string? ContactCellPhone { get; set; }

    public bool State { get; set; }

    public string? Acronyms { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedUser { get; set; }

    public virtual User? CreatedUserNavigation { get; set; }

    public virtual User? UpdatedUserNavigation { get; set; }

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
