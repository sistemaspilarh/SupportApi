using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class TicketStatusHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string? Coment { get; set; }

    public int? PreviousStatusId { get; set; }

    public int NewStatusId { get; set; }

    public int ProcessedBy { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public virtual Status NewStatus { get; set; } = null!;

    public virtual Status? PreviousStatus { get; set; }

    public virtual User ProcessedByNavigation { get; set; } = null!;

    public virtual Ticket Ticket { get; set; } = null!;
}
