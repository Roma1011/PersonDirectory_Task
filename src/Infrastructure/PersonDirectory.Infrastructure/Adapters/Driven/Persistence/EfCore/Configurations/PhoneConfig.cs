using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Core.Domain.Entities.PhoneNumber;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Configurations;

internal class PhoneConfig : IEntityTypeConfiguration<PhoneNumber>
{
    public void Configure(EntityTypeBuilder<PhoneNumber> phoneNumber)
    {
        phoneNumber.ToTable(nameof(PhoneNumber));
        phoneNumber.HasKey(x => x.Id);
        phoneNumber.Property(x => x.Number).HasMaxLength(50).IsRequired();
        phoneNumber.Property(x => x.Type).HasConversion<int>();
    }
}