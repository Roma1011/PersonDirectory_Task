using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Core.Domain.Entities.Person;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Configurations;

internal class PersonConfig : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> person)
    {
        person.ToTable(nameof(Person));
        person.HasKey(x => x.Id);
        person.Property(x => x.Id).ValueGeneratedOnAdd();
        person.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
        person.Property(x => x.LastName).HasMaxLength(50).IsRequired();
        person.Property(x => x.PersonalNumber).HasMaxLength(11).IsRequired();
        person.HasIndex(x => x.PersonalNumber).IsUnique();
        person.Property(x => x.Gender).HasConversion<int>();
        person.Property(x => x.ImagePath).HasMaxLength(500);
        person.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId);

        person.HasMany(x => x.Phones).WithOne().HasForeignKey(p => p.PersonId).OnDelete(DeleteBehavior.Cascade);
        person.HasMany(x => x.Relations).WithOne().HasForeignKey(r => r.PersonId).OnDelete(DeleteBehavior.Cascade);

        person.Navigation(x => x.Phones).UsePropertyAccessMode(PropertyAccessMode.Field);
        person.Navigation(x => x.Relations).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}