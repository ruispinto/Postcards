using System.Threading;

namespace Postcards.Utility.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            var mail = "";
            var pw = "";
            var host = "";
            var port = 0;

            var client = new System.Net.Mail.SmtpClient(host, port)
            {
                Credentials = new System.Net.NetworkCredential(mail, pw),
                EnableSsl = true
            };

            return client.SendMailAsync(
                new System.Net.Mail.MailMessage(mail, email, subject, message)
                {
                    IsBodyHtml = true
                });
        }
    }
}