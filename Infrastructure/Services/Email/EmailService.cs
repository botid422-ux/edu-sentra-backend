using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;



namespace SchoolManagement.Infrastructure.Services.Email
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string body);
        Task<bool> SendBulkEmailAsync(List<string> toEmails, string subject, string body);
    }
    public class SmtpSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string SenderName { get; set; }
        public string SenderEmail { get; set; }
        public string Password { get; set; }
    }
                                                                //public class EmailSender : IEmailSender
                                                                //{
                                                                //    private readonly SmtpSettings _smtpSettings;
                                                                //    public EmailSender(IOptions<SmtpSettings> smtpSettings)
                                                                //    {
                                                                //        _smtpSettings = smtpSettings.Value;
                                                                //    }

                                                                //    public async Task SendEmailAsync(string toEmail, string subject, string body)
                                                                //    {
                                                                //        var email = new MimeMessage();
                                                                //        email.From.Add(MailboxAddress.Parse(_smtpSettings.SenderEmail));
                                                                //        email.To.Add(MailboxAddress.Parse(toEmail));
                                                                //        email.Subject = subject;
                                                                //        email.Body = new TextPart(MimeKit.Text.TextFormat.Text) { Text = body };

                                                                //        using var smtp = new SmtpClient();
                                                                //        await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                                                                //        await smtp.AuthenticateAsync(_smtpSettings.SenderEmail, _smtpSettings.Password);
                                                                //        await smtp.SendAsync(email);
                                                                //        await smtp.DisconnectAsync(true);
                                                                //    }
                                                                //}
    public class RoundRobinEmailService : IEmailService
    {
        private readonly List<SmtpSettings> _smtpSettingsList;
        private int _currentIndex = 0;
        private readonly object _lock = new();

        public RoundRobinEmailService(IOptions<List<SmtpSettings>> smtpSettings)
        {
            _smtpSettingsList = smtpSettings.Value;
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                SmtpSettings _smtpSettings;
                lock (_lock)
                {
                    _smtpSettings = _smtpSettingsList[_currentIndex];
                    _currentIndex = (_currentIndex + 1) % _smtpSettingsList.Count;
                }
                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_smtpSettings.SenderEmail));
                email.To.Add(MailboxAddress.Parse(toEmail));
                email.Subject = subject;
                email.Body = new TextPart(TextFormat.Html)
                {
                    Text = body
                };

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_smtpSettings.SenderEmail, _smtpSettings.Password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                return true;
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> SendBulkEmailAsync(List<string> toEmails, string subject, string body)
        {
            try
            {
                SmtpSettings _smtpSettings;
                lock (_lock)
                {
                    _smtpSettings = _smtpSettingsList[_currentIndex];
                    _currentIndex = (_currentIndex + 1) % _smtpSettingsList.Count;
                }
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_smtpSettings.SenderEmail, _smtpSettings.Password);

                var email = new MimeMessage();
                email.From.Add(MailboxAddress.Parse(_smtpSettings.SenderEmail));
                foreach (var toEmail in toEmails)
                {
                    email.Bcc.Add(MailboxAddress.Parse(toEmail));
                }
                email.Subject = subject;
                email.Body = new TextPart(TextFormat.Html) { Text = body };
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending bulk email: {ex.Message}");
                return false;
            }
        }
    }
}





