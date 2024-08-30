using System;
using InteractuaMovilSmsApi = InteractuaMovil.ContactoSms.Api.SmsApi;
using Microsoft.AspNetCore.Mvc;
using SupportApi.Models.DTO;

namespace SupportApi.Services.SmsService
{
    public class SmsService : ISmsService
    {
        private readonly IConfiguration _config;
        private readonly InteractuaMovilSmsApi _sdk;
        public SmsService(IConfiguration config)
        {
            _config = config;
            var apiKey = config.GetValue<string>("SmsSettings:ApiKey");
            var apiSecret = config.GetValue<string>("SmsSettings:ApiSecret");
            var apiUrl = config.GetValue<string>("SmsSettings:ApiUrl");

            _sdk = new InteractuaMovilSmsApi(apiKey, apiSecret, apiUrl);
        }

        public async Task<ActionResult<object>> SendMessage(DtoSms request)
        {
            object jsonReturn;
            try
            {
                var response = await Task.Run(() => _sdk.Messages.SendToContact(request.Misdn, request.Message));
                if (response.isOk)
                {
                    jsonReturn = new { message = "Se envió con éxito", code = 200 };
                    return jsonReturn;
                }
                else
                {
                    jsonReturn = new { message = "No se envio el mensaje", code = 200 };
                    return jsonReturn;
                } 
            }
            catch (Exception ex)
            {
                jsonReturn = new
                {
                    message = "Error: " + ex.Message,
                    code = 400
                };
                return jsonReturn;
            }
        }
    }
}
