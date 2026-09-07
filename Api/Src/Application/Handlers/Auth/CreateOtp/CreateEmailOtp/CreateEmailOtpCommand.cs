using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.CreateOtp.CreateEmailOtp;

public sealed record CreateEmailOtpCommand(string Email) : Command;