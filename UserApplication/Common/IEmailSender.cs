namespace UserApplication.Common;

public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body);
}
