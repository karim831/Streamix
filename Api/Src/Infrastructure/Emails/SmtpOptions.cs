using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Emails;

public sealed record SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required, MinLength(1)]
    public required string Host { get; init; }

    [Range(1, 65535)]
    public int Port { get; init; }

    [Required, MinLength(1)]
    public required string UserName { get; init; }

    [Required, MinLength(1)]
    public required string Password { get; init; }

    [Required, EmailAddress]
    public required string EmailSender { get; init; }

    [Required, MinLength(1), MaxLength(100)]
    public required string SenderName { get; init; }
}