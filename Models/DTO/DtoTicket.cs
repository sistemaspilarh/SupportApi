using Org.BouncyCastle.Bcpg.OpenPgp;

namespace SupportApi.Models.DTO
{
    public class DtoTicket
    {
        public int Id { get; set; } = 0;
        public int CreatedUser { get; set; } = 0;
        public int CategoryID { get; set; } = 0;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int StatusId { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
        public DateTime UpdatedAt { get; set; } = DateTime.MinValue;
        public string ProcessedBy { get; set; } = string.Empty;
        public List<TicketAttachments> Attachments { get; set; } = new List<TicketAttachments>();
    }
    public class DtoManualTicket
    {
        public int Id { get; set; } = 0;
        public int BranchId {  get; set; } = 0;
        public int UserAttendId { get; set; } = 0;
        public string UserAttendEmail { get; set; } = string.Empty;
        public int SubCatId { get; set; } = 0;
        public int ProcessedBy { get; set; } = 0;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string UserResponse {  get; set; } = string.Empty;
        public string SResponse {  get; set; } = string.Empty;
        public List<TicketAttachments> AttachmentsUser { get; set; } = new List<TicketAttachments>();
        public List<TicketAttachments> AttachmentsSolution { get; set; } = new List<TicketAttachments>();
    }


    public class TicketAttachments
    {
        public int Id { get; set; } = 0;
        public int TicketID { get; set; } = 0;
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public byte[]? FileData { get; set; } = new byte[0];
        public DateTime CreatedAt { get; set; } = DateTime.MinValue;
    }
    public class ProcessTicket
    {
        public int TicketId { get; set; } = 0;
        public int StatusId { get; set; } = 0;
        public string Coment { get; set; } = string.Empty;
        public string ComentSolution { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; } = DateTime.MinValue;
        public string ProcessedBy { get; set; } = string.Empty;
        public bool IsAssign {  get; set; } = false;
        public List<TicketAttachments> Attachments { get; set; } = new List<TicketAttachments>();
        public List<TicketAttachments> AttachmentsTechSolution { get; set; } = new List<TicketAttachments>();
    }
    public class TicketProcessingTask
    {
        public int TicketId { get; set; } = 0;
        public List<string> Emails { get; set; } = [];
        public List<string> PhoneNumbers { get; set; } = [];
        public string EmailBody { get; set; } = string.Empty;
        public string SmsMessage { get; set; } = string.Empty;
        public List<TicketAttachments> Attachments { get; set; } = new List<TicketAttachments>();
    }
    public class GenericList
    {
        public int Id { get; set; } = 0;
        public string Name { get; set; } = string.Empty;
    }
}
