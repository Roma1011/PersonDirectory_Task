using PersonDirectory.Core.Application.Ports.Driver;
using PersonDirectory.Core.Domain.Entities.Person;
using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;
using PersonDirectory.Core.Exceptions;
using PersonDirectory.Core.UseCase.DTOs;
using PersonDirectory.Core.UseCase.Ports.Driven.Persistence;
using PersonDirectory.Core.UseCase.Ports.Driven.Storage;

namespace PersonDirectory.Core.Application.UseCases.Persons;

[Scoped]
internal sealed class PersonUseCase(
    IPersonRepository persons,
    ICityRepository cities,
    IImageStorage images,
    IUnitOfWork uow) : IPersonUseCase
{
    public async Task<int> CreateAsync(CreatePersonDto request, CancellationToken ct = default)
    {
        if (await cities.GetByIdAsync(request.CityId, ct) is null)
            throw new NotFoundException("City.NotFound");
        if (await persons.ExistsByPersonalNumberAsync(request.PersonalNumber, null, ct))
            throw new DomainException("Person.PersonalNumber.Duplicate");

        var person = Person.Create(
            request.FirstName, request.LastName, request.Gender, request.PersonalNumber, request.BirthDate, request.CityId,
            request.Phones?.Select(phone => (phone.Type, phone.Number)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        await persons.AddAsync(person, ct);
        await uow.SaveChangesAsync(ct);
        return person.Id;
    }

    public async Task UpdateAsync(UpdatePersonDto request, CancellationToken ct = default)
    {
        var person = await persons.GetWithDetailsAsync(request.Id, ct)
                     ?? throw new NotFoundException("Person.NotFound");

        if (await cities.GetByIdAsync(request.CityId, ct) is null)
            throw new NotFoundException("City.NotFound");
        if (await persons.ExistsByPersonalNumberAsync(request.PersonalNumber, request.Id, ct))
            throw new DomainException("Person.PersonalNumber.Duplicate");

        person.UpdateCore(
            request.FirstName, request.LastName, request.Gender, request.PersonalNumber, request.BirthDate, request.CityId,
            request.Phones?.Select(phone => (phone.Type, phone.Number)),
            DateOnly.FromDateTime(DateTime.UtcNow));

        await uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var person = await persons.GetWithDetailsAsync(id, ct)
                     ?? throw new NotFoundException("Person.NotFound");

        if (!string.IsNullOrEmpty(person.ImagePath))
            await images.DeleteAsync(person.ImagePath, ct);

        persons.Remove(person);
        await uow.SaveChangesAsync(ct);
    }

    public async Task<PersonDetailsDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var person = await persons.GetWithDetailsAsync(id, ct)
                     ?? throw new NotFoundException("Person.NotFound");

        var relatedIds = person.Relations.Select(relation => relation.RelatedPersonId).Distinct().ToList();
        var relatedNames = new Dictionary<int, string>();

        foreach (var relatedId in relatedIds)
        {
            var relatedPerson = await persons.GetByIdAsync(relatedId, ct);
            if (relatedPerson != null)
                relatedNames[relatedId] = $"{relatedPerson.FirstName} {relatedPerson.LastName}";
        }

        return new PersonDetailsDto(
            person.Id, person.FirstName, person.LastName, person.Gender, person.PersonalNumber, person.BirthDate,
            person.CityId, person.City?.Name ?? string.Empty, person.ImagePath,
            person.Phones.Select(phone => new PhoneDto(phone.Type, phone.Number)).ToList(),
            person.Relations.Select(relation => new RelationDto(
                relation.RelatedPersonId,
                relatedNames.TryGetValue(relation.RelatedPersonId, out var fullName) ? fullName : string.Empty,
                relation.Type)).ToList());
    }

    public async Task<string> UploadImageAsync(int personId, Stream content, string fileName, CancellationToken ct = default)
    {
        var person = await persons.GetByIdAsync(personId, ct)
                     ?? throw new NotFoundException("Person.NotFound");

        if (!string.IsNullOrEmpty(person.ImagePath))
            await images.DeleteAsync(person.ImagePath, ct);

        var path = await images.SaveAsync(content, fileName, ct);
        person.SetImage(path);
        await uow.SaveChangesAsync(ct);
        return path;
    }

    public async Task AddRelationAsync(int personId, int relatedPersonId, RelationType type, CancellationToken ct = default)
    {
        var person = await persons.GetWithDetailsAsync(personId, ct)
                     ?? throw new NotFoundException("Person.NotFound");
        var relatedPerson = await persons.GetByIdAsync(relatedPersonId, ct)
                            ?? throw new NotFoundException("Person.NotFound");

        person.AddRelation(relatedPerson.Id, type);
        await uow.SaveChangesAsync(ct);
    }

    public async Task RemoveRelationAsync(int personId, int relatedPersonId, RelationType type, CancellationToken ct = default)
    {
        var person = await persons.GetWithDetailsAsync(personId, ct)
                     ?? throw new NotFoundException("Person.NotFound");

        person.RemoveRelation(relatedPersonId, type);
        await uow.SaveChangesAsync(ct);
    }

    public Task<PagedResult<PersonListItemDto>> SearchAsync(PersonSearchQuery query, CancellationToken ct = default)
        => persons.SearchAsync(query, ct);

    public Task<IReadOnlyList<RelatedPersonsReportRow>> RelatedPersonsReportAsync(CancellationToken ct = default)
        => persons.RelatedPersonsReportAsync(ct);
}
