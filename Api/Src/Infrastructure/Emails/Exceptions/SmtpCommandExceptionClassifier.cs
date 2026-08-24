using MailKit.Net.Smtp;

namespace Infrastructure.Emails.Exceptions;

internal static class SmtpCommandExceptionClassifier
{
    public static bool IsTransient(SmtpCommandException ex)
    {
        var statusCode = (int)ex.StatusCode;

        return statusCode is >= 400 and < 500;
    }
}