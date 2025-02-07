using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit.Text;
using MimeKit;
using SupportApi.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using SupportApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SupportApi.Services.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;
        private readonly SupportPilarhContext _context;
        public EmailService(SupportPilarhContext context, IConfiguration config, HttpClient httpClient)
        {
            _context = context;
            _config = config;
            _httpClient = httpClient;
        }
        public async Task<ActionResult<object>> SendEmail(DtoEmail request)
        {
            object jsonReturn;
            try
            {

                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_config.GetSection("EmailUsername").Value));
                email.To.Add(MailboxAddress.Parse(request.To));
                email.Subject = request.Subject;
                email.Body = new TextPart(TextFormat.Html) { Text = request.Body };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_config.GetSection("EmailHost").Value, 26, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config.GetSection("EmailUsername").Value, _config.GetSection("EmailPassword").Value);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                jsonReturn = new { message = "Se envió con éxito", code = 200 };
                return jsonReturn;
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
        public async Task<ActionResult<object>> SendEmailAttachments(DtoEmail request)
        {
            object jsonReturn;
            try
            {
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_config.GetSection("EmailUsername").Value));
                email.To.Add(MailboxAddress.Parse(request.To));
                email.Subject = request.Subject;

                var bodyBuilder = new BodyBuilder
                {
                    HtmlBody = request.Body
                };

                // Adjuntar archivos si existen
                if (request.Attachments != null)
                {
                    foreach (var attachment in request.Attachments)
                    {
                        bodyBuilder.Attachments.Add(attachment.FileName, attachment.FileData, ContentType.Parse(attachment.ContentType));
                    }
                }

                email.Body = bodyBuilder.ToMessageBody();

                using var smtp = new SmtpClient();
                smtp.Timeout = 30000;
                await smtp.ConnectAsync(_config.GetSection("EmailHost").Value, 26, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config.GetSection("EmailUsername").Value, _config.GetSection("EmailPassword").Value);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);

                jsonReturn = new { message = "Se envió con éxito", code = 200 };
                return jsonReturn;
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
        public async Task<ActionResult<object>> SendEmailAList(DtoEmail request, List<ContactList> contactList)
        {
            object jsonReturn;
            try
            {
                using var smtp = new SmtpClient();
                smtp.Timeout = 30000;
                await smtp.ConnectAsync(_config.GetSection("EmailHost").Value, 26, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_config.GetSection("EmailUsername").Value, _config.GetSection("EmailPassword").Value);

                foreach (var contact in contactList)
                {
                    try
                    {
                        var email = new MimeMessage();
                        email.From.Add(MailboxAddress.Parse(_config.GetSection("EmailUsername").Value));
                        email.To.Add(MailboxAddress.Parse(contact.Email));
                        email.Subject = request.Subject;

                        var bodyBuilder = new BodyBuilder
                        {
                            HtmlBody = request.Body
                        };
                        // Adjuntar archivos si existen
                        if (request.Attachments != null)
                        {
                            foreach (var attachment in request.Attachments)
                            {
                                bodyBuilder.Attachments.Add(attachment.FileName, attachment.FileData, ContentType.Parse(attachment.ContentType));
                            }
                        }
                        email.Body = bodyBuilder.ToMessageBody();
                        await smtp.SendAsync(email);
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
               
                await smtp.DisconnectAsync(true);

                jsonReturn = new { message = "Se envió con éxito", code = 200 };
                return jsonReturn;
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
        public async Task<bool> SendNotificationAsync(string deviceToken, string title, string message)
        {
            var payload = new
            {
                to = deviceToken,
                title,
                body = message
            };

            var response = await _httpClient.PostAsJsonAsync("https://exp.host/--/api/v2/push/send", payload);
            return response.IsSuccessStatusCode;
        }
        public async Task<bool> SendNotificationBatchAsync(string title, string message)
        {
            var users = await _context.UserDevices
                .Where(u => !string.IsNullOrEmpty(u.DeviceToken))
                .GroupBy(u => u.DeviceToken)
                .Select(g => g.Key)
                .ToListAsync();
            var tasks = new List<Task>();

            foreach (var deviceToken in users)
            {
                var payload = new
                {
                    to = deviceToken,
                    title,
                    body = message
                };
                tasks.Add(SendNotification(payload));
            }
            try
            {
                await Task.WhenAll(tasks);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        private async Task SendNotification(object payload)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://exp.host/--/api/v2/push/send", payload);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enviando notificación: {ex.Message}");
            }
        }
    }
}
