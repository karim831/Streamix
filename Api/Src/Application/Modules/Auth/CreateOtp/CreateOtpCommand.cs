using Application.Shared.Contracts.Cqrs;

namespace Application.Modules.Auth.CreateOtp;

public sealed record CreateOtpCommand(string Email, Channel Channel) : Command;