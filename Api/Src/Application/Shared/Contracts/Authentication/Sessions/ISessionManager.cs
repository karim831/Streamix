using Domain.Identity.Users;

namespace Application.Shared.Contracts.Authentication.Sessions;

public interface ISessionManager
{
    CreatedSession Create(User user, bool rememberMe);
}