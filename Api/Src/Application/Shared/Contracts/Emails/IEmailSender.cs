namespace Application.Shared.Contracts.Emails;

public interface IEmailSender<in TModel>
{
    Task SendAsync(TModel model, CancellationToken ct);
}