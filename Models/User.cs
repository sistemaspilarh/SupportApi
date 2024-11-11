using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class User
{
    public int Id { get; set; }

    public int BranchId { get; set; }

    public string Email { get; set; } = null!;

    public string Hash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? CellPhone { get; set; }

    public bool State { get; set; }

    public bool Recent { get; set; }

    public string UserName { get; set; } = null!;

    public string? Ip { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual Branch Branch { get; set; } = null!;

    public virtual ICollection<Branch> BranchCreatedUserNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<Branch> BranchUpdatedUserNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<TicketAssigment> TicketAssigments { get; set; } = new List<TicketAssigment>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual ICollection<UserFunction> UserFunctions { get; set; } = new List<UserFunction>();

    public virtual ICollection<UserRole> UserRoleCreatedUserNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUpdatedUserNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUsers { get; set; } = new List<UserRole>();
}
