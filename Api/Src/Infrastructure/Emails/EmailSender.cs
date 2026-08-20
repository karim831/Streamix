using Application.Shared.Contracts.Emails;
using FluentEmail.Core;
using FluentEmail.Core.Models;

namespace Infrastructure.Emails;

internal sealed class EmailSender(IFluentEmail fluentEmail) : IEmailSender
{
    public async Task<SendResponse> SendAsync<TModel>(
        string to,
        string subject,
        string templatePath,
        TModel model)
    {
        return await fluentEmail
            .To(to)
            .Subject(subject)
            .UsingTemplateFromFile(templatePath, model)
            .SendAsync();
    } 
}