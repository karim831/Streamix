using Core.Entities.Identity;

namespace Application.Shared.Contracts.Authentication.Sessions;

public interface ISessionManager
{
    CreatedSession Create(User user, bool rememberMe);
}