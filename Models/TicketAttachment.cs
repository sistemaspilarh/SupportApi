using System;
using System.Collections.Generic;

namespace SupportApi.Models;

public partial class TicketAttachment
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string? FileName { get; set; }

    public string? ContentType { get; set; }

    public byte[]? FileData { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;
}
