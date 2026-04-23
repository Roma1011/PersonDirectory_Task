using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;
using PersonDirectory.Core.UseCase.DTOs;

namespace PersonDirectory.Core.Application.Ports.Driver;

[Scoped]
public interface IPersonUseCase
{
    Task<int> CreateAsync(CreatePersonDto request, CancellationToken ct = default);
    Task UpdateAsync(UpdatePersonDto request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<PersonDetailsDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<string> UploadImageAsync(int personId, Stream content, string fileName, CancellationToken ct = default);
    Task AddRelationAsync(int personId, int relatedPersonId, RelationType type, CancellationToken ct = default);
    Task RemoveRelationAsync(int personId, int relatedPersonId, RelationType type, CancellationToken ct = default);
    Task<PagedResult<PersonListItemDto>> SearchAsync(PersonSearchQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<RelatedPersonsReportRow>> RelatedPersonsReportAsync(CancellationToken ct = default);
}