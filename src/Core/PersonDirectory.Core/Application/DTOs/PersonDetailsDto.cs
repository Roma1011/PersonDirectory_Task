using PersonDirectory.Core.Domain.Entities.Person.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record PersonDetailsDto(
    int Id, string FirstName, string LastName,
    Gender Gender, string PersonalNumber, DateOnly BirthDate,
    int CityId, string CityName, string? ImagePath,
    IReadOnlyList<PhoneDto> Phones,
    IReadOnlyList<RelationDto> Relations);