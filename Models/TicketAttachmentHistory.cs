using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class TicketAttachmentHistory
{
    public int Id { get; set; }

    public int TicketHistoryId { get; set; }

    public string? FileName { get; set; }

    public string? ContentType { get; set; }

    public byte[]? FileData { get; set; }

    public bool IsTechSolution { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TicketStatusHistory TicketHistory { get; set; } = null!;
}
