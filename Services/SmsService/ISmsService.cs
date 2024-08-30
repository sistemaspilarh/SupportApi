using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.SmsService
{
    public interface ISmsService
    {
        Task<ActionResult<object>> SendMessage(DtoSms request);
    }
}
