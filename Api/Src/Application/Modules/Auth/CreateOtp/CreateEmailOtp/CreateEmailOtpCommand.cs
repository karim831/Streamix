using Application.Shared.Contracts.Cqrs;

namespace Application.Modules.Auth.CreateOtp.CreateEmailOtp;

public sealed record CreateEmailOtpCommand(string Email) : Command;