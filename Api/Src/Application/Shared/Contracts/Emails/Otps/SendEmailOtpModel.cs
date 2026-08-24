namespace Application.Shared.Contracts.Emails.Otps;

public sealed record SendEmailOtpModel(
    string Subject,
    string RecipientEmail,
    string OtpCode);