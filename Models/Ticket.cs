using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Ticket
{
    public int Id { get; set; }

    public int CreatedUser { get; set; }

    public int CategoryId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public int StatusId { get; set; }

    public bool? IsCreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual User CreatedUserNavigation { get; set; } = null!;

    public virtual Status Status { get; set; } = null!;

    public virtual ICollection<TicketAssigment> TicketAssigments { get; set; } = new List<TicketAssigment>();

    public virtual ICollection<TicketAttachment> TicketAttachments { get; set; } = new List<TicketAttachment>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
