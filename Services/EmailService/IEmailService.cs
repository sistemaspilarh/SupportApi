

using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.EmailService
{
    public interface IEmailService
    {
        Task<ActionResult<object>> SendEmail(DtoEmail request);
        Task<ActionResult<object>> SendEmailAttachments(DtoEmail request);
        Task<ActionResult<object>> SendEmailAList(DtoEmail request, List<ContactList> contactLists);
        Task<bool> SendNotificationAsync(string deviceToken, string title, string message);
        Task<bool> SendNotificationBatchAsync(string title, string message);
    }
}
