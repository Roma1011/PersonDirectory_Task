using PersonDirectory.Core.Domain.Entities.Person;
using PersonDirectory.Core.UseCase.DTOs;

namespace PersonDirectory.Core.UseCase.Ports.Driven.Persistence;

[Scoped]
internal interface IPersonRepository
{
    Task<Person?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Person?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsByPersonalNumberAsync(string personalNumber, int? excludeId, CancellationToken ct = default);
    Task AddAsync(Person person, CancellationToken ct = default);
    void Remove(Person person);

    Task<PagedResult<PersonListItemDto>> SearchAsync(PersonSearchQuery q, CancellationToken ct = default);
    Task<IReadOnlyList<RelatedPersonsReportRow>> RelatedPersonsReportAsync(CancellationToken ct = default);
}
