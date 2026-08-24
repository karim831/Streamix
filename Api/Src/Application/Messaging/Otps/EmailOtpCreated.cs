namespace Application.Messaging.Otps;


public record EmailOtpCreated(string Email, string Code);