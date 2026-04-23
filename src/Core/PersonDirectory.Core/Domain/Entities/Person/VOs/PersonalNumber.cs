using PersonDirectory.Core.Exceptions;

namespace PersonDirectory.Core.Domain.Entities.Person.VOs;

/// <summary>11-digit personal ID.</summary>
public sealed class PersonalNumber
{
    public string Value { get; }
    private PersonalNumber(string value) => Value = value;

    public static PersonalNumber Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 11 || !value.All(char.IsDigit))
            throw new DomainException("Person.PersonalNumber.Invalid");
        return new PersonalNumber(value);
    }

    public override string ToString() => Value;
}