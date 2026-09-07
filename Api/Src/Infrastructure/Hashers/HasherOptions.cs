namespace Infrastructure.Hashers;

public sealed class HasherOptions
{
    public const string SectionName = "Hasher";
    public string Key { get; init; } = null!;
}