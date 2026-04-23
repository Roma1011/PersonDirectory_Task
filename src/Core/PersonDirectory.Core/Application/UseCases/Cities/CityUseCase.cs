using PersonDirectory.Core.Application.Ports.Driver;
using PersonDirectory.Core.UseCase.DTOs;
using PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

namespace PersonDirectory.Core.Application.UseCases.Cities;

[Scoped]
internal sealed class CityUseCase(ICityRepository cities) : ICityUseCase
{
    public async Task<IReadOnlyList<CityListItemDto>> ListAsync(CancellationToken ct = default)
        => (await cities.ListAsync(ct))
            .Select(city => new CityListItemDto(city.Id, city.Name))
            .ToList();
}
