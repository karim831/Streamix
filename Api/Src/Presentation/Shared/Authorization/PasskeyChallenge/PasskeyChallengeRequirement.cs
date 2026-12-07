using Microsoft.AspNetCore.Authorization;

namespace Presentation.Shared.Authorization.PasskeyChallenge;

public sealed class PasskeyChallengeRequirement(string expectedOperation) : IAuthorizationRequirement
{
    public const string AttestationPolicy = "PasskeyChallenge.Attestation";
    public const string AssertionPolicy = "PasskeyChallenge.Assertion";
    
    public string ExpectedOperation { get; } = expectedOperation;
}
