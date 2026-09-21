using Domain.Identity.Sessions;

namespace Application.Shared.Contracts.Authentication.Sessions;

public record CreatedSession(Session Session, string Token);