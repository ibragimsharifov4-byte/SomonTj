namespace Domain.Interfaces;

public interface dotnetIEmailSender
{
    Task SendEmailAsync(string to , string subject , string body);
}
