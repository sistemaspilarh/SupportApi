using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class TicketStatusHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string? Coment { get; set; }

    public string? ComentSolution { get; set; }

    public int? PreviousStatusId { get; set; }

    public int NewStatusId { get; set; }

    public string ProcessedBy { get; set; } = null!;

    public DateTime? ProcessedAt { get; set; }

    public virtual Status NewStatus { get; set; } = null!;

    public virtual Status? PreviousStatus { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;

    public virtual ICollection<TicketAttachmentHistory> TicketAttachmentHistories { get; set; } = new List<TicketAttachmentHistory>();
}
