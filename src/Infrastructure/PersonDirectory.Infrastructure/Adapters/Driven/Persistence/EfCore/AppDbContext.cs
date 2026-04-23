using Microsoft.EntityFrameworkCore;
using PersonDirectory.Core.Domain.Entities.City;
using PersonDirectory.Core.Domain.Entities.Person;
using PersonDirectory.Core.Domain.Entities.PersonRelation;
using PersonDirectory.Core.Domain.Entities.PhoneNumber;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore;

internal class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}

    public DbSet<Person>         Persons   => Set<Person>();
    public DbSet<City>           Cities    => Set<City>();
    public DbSet<PhoneNumber>    Phones    => Set<PhoneNumber>();
    public DbSet<PersonRelation> Relations => Set<PersonRelation>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}