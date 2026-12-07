using System.Security.Claims;

namespace Application.Shared.Contracts.Authentication.Contexts;

public interface IUserContext
{
    Guid UserId { get; }
}