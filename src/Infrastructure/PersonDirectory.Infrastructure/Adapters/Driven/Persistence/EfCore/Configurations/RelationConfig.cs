using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PersonDirectory.Core.Domain.Entities.PersonRelation;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Configurations;

internal class RelationConfig : IEntityTypeConfiguration<PersonRelation>
{
    public void Configure(EntityTypeBuilder<PersonRelation> personRelation)
    {
        personRelation.ToTable(nameof(PersonRelation));
        personRelation.HasKey(x => x.Id);
        personRelation.Property(x => x.Type).HasConversion<int>();
        personRelation.HasIndex(x => new { x.PersonId, x.RelatedPersonId, x.Type }).IsUnique();
    }
}