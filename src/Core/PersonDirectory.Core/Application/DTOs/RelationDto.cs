using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record RelationDto(int RelatedPersonId, string RelatedPersonFullName, RelationType Type);