using PersonDirectory.Core.UseCase.DTOs;

namespace PersonDirectory.Core.Application.Ports.Driver;

[Scoped]
public interface ICityUseCase
{
    Task<IReadOnlyList<CityListItemDto>> ListAsync(CancellationToken ct = default);
}