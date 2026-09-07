using Humanizer;
using Infrastructure.Authentication.Otps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class OtpConfiguration : IEntityTypeConfiguration<OtpChallenge>
{
    public void Configure(EntityTypeBuilder<OtpChallenge> builder)
    {
        builder.ToTable($"{nameof(OtpChallenge).Pluralize()}", "otp");
        
        builder.HasKey(o => o.Destination);
        
        builder.Property(o => o.Destination)
            .HasMaxLength(320);
    }
}