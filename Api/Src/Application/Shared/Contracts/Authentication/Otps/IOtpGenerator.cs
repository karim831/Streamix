namespace Application.Shared.Contracts.Authentication.Otps;

public interface IOtpGenerator
{
    OtpGenerated Generate();
}