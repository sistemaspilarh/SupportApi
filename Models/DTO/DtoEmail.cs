namespace SupportApi.Models.DTO
{
    public class DtoEmail
    {
        public string To { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public List<EmailAttachment> Attachments { get; set; } = new List<EmailAttachment>();
    }
    public class ContactList
    {
        public string Email { get; set; } = string.Empty;
        public string CellPhone {  get; set; } = string.Empty; 
    }
    public class EmailAttachment
    {
        public string FileName { get; set; } = string.Empty;
        public byte[] FileData { get; set; } = [];
        public string ContentType { get; set; } = string.Empty;
    }
}
