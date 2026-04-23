using PersonDirectory.Core.Domain.Entities.Person.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record PersonListItemDto(
    int Id, string FirstName, string LastName,
    string PersonalNumber, Gender Gender, DateOnly BirthDate,
    int CityId, string CityName, string? ImagePath);