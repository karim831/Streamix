namespace Presentation.Shared.Authorization.PasskeyChallenge;

internal sealed record PasskeyChallengeFailure(int StatusCode, string Code, string Message)
{
    public const string ItemKey = "PasskeyChallengeFailure";

    public static readonly PasskeyChallengeFailure Missing = new(
        StatusCodes.Status400BadRequest,
        "PASSKEY_CHALLENGE_MISSING",
        "A passkey challenge is required. Request passkey options first.");

    public static readonly PasskeyChallengeFailure WrongOperation = new(
        StatusCodes.Status400BadRequest,
        "PASSKEY_CHALLENGE_WRONG_OPERATION",
        "This passkey challenge was issued for a different operation. Request new options.");
}