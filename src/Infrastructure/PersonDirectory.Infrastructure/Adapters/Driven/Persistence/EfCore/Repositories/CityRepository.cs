using Microsoft.EntityFrameworkCore;
using PersonDirectory.Core.Domain.Entities.City;
using PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Persistence.EfCore.Repositories;

[Scoped]
internal sealed class CityRepository(AppDbContext ctx) : ICityRepository
{
    public Task<City?> GetByIdAsync(int id, CancellationToken ct = default)
        => ctx.Cities.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<City>> ListAsync(CancellationToken ct = default)
        => await ctx.Cities.OrderBy(c => c.Name).ToListAsync(ct);
}