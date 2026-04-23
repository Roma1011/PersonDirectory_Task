using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Core.Domain.Entities.City;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Configurations;

internal class CityConfig : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> city)
    {
        city.ToTable(nameof(City));
        city.HasKey(x => x.Id);
        city.Property(x => x.Name).HasMaxLength(100).IsRequired();
    }
}