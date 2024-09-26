using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class Status
{
    public int Id { get; set; }

    public string StatusName { get; set; } = null!;

    public string? Coments { get; set; }

    public bool State { get; set; }

    public int? Orden { get; set; }

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryNewStatuses { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryPreviousStatuses { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
