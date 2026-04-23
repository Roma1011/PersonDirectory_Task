using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record RelatedPersonsReportRow(int PersonId, string FullName, RelationType Type, int Count);