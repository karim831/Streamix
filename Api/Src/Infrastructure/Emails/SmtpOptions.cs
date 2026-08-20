namespace Infrastructure.Emails;

internal sealed record SmtpOptions(
    string Host,
    int Port,
    string UserName,
    string Password,
    string EmailSender,
    string SenderName)
{
    public const string SmtpSection = "Smtp";
}