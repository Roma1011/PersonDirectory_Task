using PersonDirectory.Core.Domain.Base;

namespace PersonDirectory.Core.Domain.Entities.City;

internal sealed class City : Entity<int>
{
    public string Name { get; private set; } = default!;
    private City() { }
    public City(string name) { Name = name; }
}
