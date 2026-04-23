using PersonDirectory.Core.Domain.Entities.Person.Enums;

namespace PersonDirectory.Core.UseCase.DTOs;

public record PersonSearchQuery(
    string? Quick,
    string? FirstName, string? LastName, string? PersonalNumber,
    Gender? Gender, int? CityId,
    DateOnly? BirthDateFrom, DateOnly? BirthDateTo,
    int Page = 1, int PageSize = 20);