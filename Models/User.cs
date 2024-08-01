using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class User
{
    public int Id { get; set; }

    public int? BranchId { get; set; }

    public string? Email { get; set; }

    public string? Hash { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? CellPhone { get; set; }

    public bool? State { get; set; }

    public bool? Recent { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? CreatedUser { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? UpdatedUser { get; set; }

    public virtual Branch? Branch { get; set; }

    public virtual ICollection<Branch> BranchCreatedUserNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<Branch> BranchUpdatedUserNavigations { get; set; } = new List<Branch>();

    public virtual ICollection<Category> CategoryCreatedUserNavigations { get; set; } = new List<Category>();

    public virtual ICollection<Category> CategoryUpdatedUserNavigations { get; set; } = new List<Category>();

    public virtual ICollection<FunctionCategory> FunctionCategoryCreatedUserNavigations { get; set; } = new List<FunctionCategory>();

    public virtual ICollection<FunctionCategory> FunctionCategoryUpdatedUserNavigations { get; set; } = new List<FunctionCategory>();

    public virtual ICollection<Function> FunctionCreatedUserNavigations { get; set; } = new List<Function>();

    public virtual ICollection<Function> FunctionUpdatedUserNavigations { get; set; } = new List<Function>();

    public virtual ICollection<TicketAssigment> TicketAssigmentCreatedUserNavigations { get; set; } = new List<TicketAssigment>();

    public virtual ICollection<TicketAssigment> TicketAssigmentUsers { get; set; } = new List<TicketAssigment>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public virtual ICollection<UserFunction> UserFunctionCreatedUserNavigations { get; set; } = new List<UserFunction>();

    public virtual ICollection<UserFunction> UserFunctionUsers { get; set; } = new List<UserFunction>();

    public virtual ICollection<UserRole> UserRoleCreatedUserNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUpdatedUserNavigations { get; set; } = new List<UserRole>();

    public virtual ICollection<UserRole> UserRoleUsers { get; set; } = new List<UserRole>();
}
