using System.ComponentModel.DataAnnotations;

namespace Application.Shared.Options;

public sealed record PasskeyOptions
{
    public const string SectionName = "Passkeys";

    [Range(1, 1000)]
    public int MaxPasskeysPerUser { get; init; } = 10;

    [Range(1, 256)]
    public int MaxPasskeyNameLength { get; init; } = 64;
}
