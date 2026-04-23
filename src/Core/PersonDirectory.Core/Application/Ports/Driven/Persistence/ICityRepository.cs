using PersonDirectory.Core.Domain.Entities;
using PersonDirectory.Core.Domain.Entities.City;

namespace PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

[Scoped]
internal interface ICityRepository
{
    Task<City?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<City>> ListAsync(CancellationToken ct = default);
}
