using FluentEmail.Core.Models;

namespace Application.Shared.Contracts.Emails;

public interface IEmailSender
{
    Task<SendResponse> SendAsync<TModel>(
        string to,
        string subject,
        string templatePath,
        TModel model);
}