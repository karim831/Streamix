namespace Application.Shared.Contracts.Authentication.Sessions;

public interface ISessionTokenGenerator
{
    GeneratedSessionToken Generate(bool rememberMe);
}