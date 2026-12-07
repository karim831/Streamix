using Application.Shared.Contracts.Emails;
using Application.Shared.Contracts.Emails.Otps;
using Infrastructure.Emails.Templates;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Infrastructure.Emails.Otps;

internal class SendEmailOtpSender(
    SmtpClientService clientService,
    IOptions<SmtpOptions> options) : IEmailSender<SendEmailOtpModel>
{
    private SmtpOptions SmtpOptions => options.Value;
    
    public async Task SendAsync(SendEmailOtpModel model, CancellationToken ct)
    {
        var template = new SendEmailOtpTemplate(model);
        
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(SmtpOptions.SenderName, SmtpOptions.EmailSender));
        message.To.Add(new MailboxAddress(model.RecipientEmail, model.RecipientEmail));
        message.Subject = model.Subject;
        
        var builder = new BodyBuilder
        {
            HtmlBody = await template.RenderAsync(ct)
        };

        message.Body = builder.ToMessageBody();

        await clientService.SendAsync(message, ct);
    }
}