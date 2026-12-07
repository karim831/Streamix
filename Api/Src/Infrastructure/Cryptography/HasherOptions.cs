namespace Infrastructure.Cryptography;

public abstract record HasherOptions
{
    public const string SectionName = "Hashers:Defaults";
    
    public abstract string Key { get; init; }
}