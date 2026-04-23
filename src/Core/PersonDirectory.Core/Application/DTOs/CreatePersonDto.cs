using PersonDirectory.Core.Domain.Entities.Person.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record CreatePersonDto(string FirstName, string LastName, Gender Gender, string PersonalNumber, DateOnly BirthDate, int CityId,
    IReadOnlyList<PhoneDto>? Phones);