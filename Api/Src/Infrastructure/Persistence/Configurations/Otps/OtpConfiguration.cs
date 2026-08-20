using Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Otps;

public class OtpConfiguration : IEntityTypeConfiguration<OtpChallenge>
{
    public void Configure(EntityTypeBuilder<OtpChallenge> builder)
    {
        builder.ToTable($"{nameof(OtpChallenge)}", "otp");
        
        builder.HasKey(o => o.Email);
        
        builder.Property(o => o.Email)
            .HasMaxLength(320);
    }
}