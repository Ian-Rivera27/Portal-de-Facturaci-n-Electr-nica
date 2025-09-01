namespace AkFacturacionAPI.Filters;

public class MailSettings
{
    public SmtpSettings Smtp { get; set; }
}

public class SmtpSettings
{
    public string From { get; set; }
    public string Host { get; set; }
    public int Port { get; set; }
    public bool EnableSsl { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public bool DefaultCredentials { get; set; }
}