using PersonDirectory.Core.Exceptions;

namespace PersonDirectory.Core.Domain.Entities.Person.VOs;

/// <summary>Birth date — must be at least 18 years old.</summary>
public sealed class BirthDate
{
    public DateOnly Value { get; }
    private BirthDate(DateOnly value) => Value = value;

    public static BirthDate Create(DateOnly value, DateOnly today)
    {
        var age = today.Year - value.Year;
        if (value > today.AddYears(-age)) age--;
        if (age < 18) throw new DomainException("Person.BirthDate.MinAge", 18);
        return new BirthDate(value);
    }
}