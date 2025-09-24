namespace UserInfrastructure.EmailSender;

public class SmtpOptions
{
    public string Host { get; set; } = null!;
    public int Port { get; set; } = 587;
    public string Username { get; set; }
    public string Password { get; set; }
    public string FromEmail { get; set; }
    public string FromName { get; set; }
    public bool UseStartTls { get; set; } = true;
}
