using System.Net.Sockets;
using Infrastructure.Emails.Exceptions;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Emails;

internal sealed class SmtpClientService(
    IOptions<SmtpOptions> options)
{
    private SmtpOptions SmtpOptions => options.Value;
    
    public async Task SendAsync(
        MimeMessage message,
        CancellationToken cancellationToken)
    {
        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync(
                SmtpOptions.Host,
                SmtpOptions.Port,
                cancellationToken: cancellationToken);

            await client.AuthenticateAsync(
                SmtpOptions.UserName,
                SmtpOptions.Password,
                cancellationToken);

            await client.SendAsync(
                message,
                cancellationToken);
        }
        catch (SocketException ex)
        {
            throw new TransientEmailException(
                "SMTP connection",
                ex);
        }
        catch (IOException ex)
        {
            throw new TransientEmailException(
                "SMTP I/O",
                ex);
        }
        catch (SmtpCommandException ex)
            when (SmtpCommandExceptionClassifier.IsTransient(ex))
        {
            throw new TransientEmailException(
                $"SMTP command ({(int)ex.StatusCode})",
                ex);
        }
    }
}