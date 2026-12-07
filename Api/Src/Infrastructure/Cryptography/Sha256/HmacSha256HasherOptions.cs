using System.ComponentModel.DataAnnotations;
using Core.DataAnnotations;

namespace Infrastructure.Cryptography.Sha256;

public record HmacSha256HasherOptions : HasherOptions
{
    public new const string SectionName = "Hashers:HmacSha256";
    
    [Required, Base64Key(32)]
    public override required string Key { get; init; }
}