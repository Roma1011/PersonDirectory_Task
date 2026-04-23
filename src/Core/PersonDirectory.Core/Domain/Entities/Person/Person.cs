using PersonDirectory.Core.Domain.Base;
using PersonDirectory.Core.Domain.Entities.Person.Enums;
using PersonDirectory.Core.Domain.Entities.Person.VOs;
using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;
using PersonDirectory.Core.Domain.Entities.PhoneNumber.Enums;
using PersonDirectory.Core.Exceptions;

namespace PersonDirectory.Core.Domain.Entities.Person;

internal sealed class Person : AggregateRoot<int>
{
    public string     FirstName      { get; private set; } = default!;
    public string     LastName       { get; private set; } = default!;
    public Gender     Gender         { get; private set; }
    public string     PersonalNumber { get; private set; } = default!;
    public DateOnly   BirthDate      { get; private set; }
    public int        CityId         { get; private set; }
    public City.City? City           { get; private set; }
    public string?    ImagePath      { get; private set; }

    private readonly List<PhoneNumber.PhoneNumber>                _phones = new();
    public           IReadOnlyCollection<PhoneNumber.PhoneNumber> Phones => _phones;

    private readonly List<PersonRelation.PersonRelation>                _relations = new();
    public           IReadOnlyCollection<PersonRelation.PersonRelation> Relations => _relations;

    private Person() { }

    public static Person Create(
        string firstName, string lastName, Gender gender,
        string personalNumber, DateOnly birthDate, int cityId,
        IEnumerable<(PhoneType Type, string Number)>? phones,
        DateOnly today)
    {
        var fn = PersonName.Create(firstName, "FirstName");
        var ln = PersonName.Create(lastName, "LastName");
        var pn = VOs.PersonalNumber.Create(personalNumber);
        var bd = VOs.BirthDate.Create(birthDate, today);

        var p = new Person
        {
            FirstName = fn.Value,
            LastName = ln.Value,
            Gender = gender,
            PersonalNumber = pn.Value,
            BirthDate = bd.Value,
            CityId = cityId
        };
        if (phones != null)
            foreach (var ph in phones) p._phones.Add(new PhoneNumber.PhoneNumber(ph.Type, ph.Number));
        return p;
    }

    public void UpdateCore(
        string firstName, string lastName, Gender gender,
        string personalNumber, DateOnly birthDate, int cityId,
        IEnumerable<(PhoneType Type, string Number)>? phones,
        DateOnly today)
    {
        var fn = PersonName.Create(firstName, "FirstName");
        var ln = PersonName.Create(lastName, "LastName");
        var pn = VOs.PersonalNumber.Create(personalNumber);
        var bd = VOs.BirthDate.Create(birthDate, today);

        FirstName = fn.Value;
        LastName  = ln.Value;
        Gender    = gender;
        PersonalNumber = pn.Value;
        BirthDate = bd.Value;
        CityId    = cityId;

        _phones.Clear();
        if (phones != null)
            foreach (var ph in phones) _phones.Add(new PhoneNumber.PhoneNumber(ph.Type, ph.Number));

        UpdatedAt = DateTime.UtcNow;
    }

    public void SetImage(string relativePath)
    {
        ImagePath = relativePath;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddRelation(int relatedPersonId, RelationType type)
    {
        if (relatedPersonId == Id)
            throw new DomainException("Person.Relation.Self");
        if (_relations.Any(r => r.RelatedPersonId == relatedPersonId && r.Type == type))
            throw new DomainException("Person.Relation.Duplicate");
        _relations.Add(new PersonRelation.PersonRelation(Id, relatedPersonId, type));
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveRelation(int relatedPersonId, RelationType type)
    {
        var r = _relations.FirstOrDefault(x => x.RelatedPersonId == relatedPersonId && x.Type == type)
                ?? throw new NotFoundException("Person.Relation.NotFound");
        _relations.Remove(r);
        UpdatedAt = DateTime.UtcNow;
    }
}
