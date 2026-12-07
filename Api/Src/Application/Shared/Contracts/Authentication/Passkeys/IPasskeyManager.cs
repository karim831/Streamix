using Core.Entities.Identity;
using Core.Results;
namespace Application.Shared.Contracts.Authentication.Passkeys;

public interface IPasskeyManager
{
    Task<string> CreatePasskeyOptionsAsync(User user);

    Task<string> CreatePasskeyAssertionOptionsAsync(User user);
    
    Task<Result> RegisterAsync(
        User user,
        string credential,
        string? passkeyName,
        CancellationToken ct);

    Task<Result<User>> AssertAsync(string credential, CancellationToken ct);
}
