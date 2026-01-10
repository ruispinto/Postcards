using System.Globalization;

namespace Postcards.Utility.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}