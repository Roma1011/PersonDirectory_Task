using System.Text.RegularExpressions;
using PersonDirectory.Core.Exceptions;

namespace PersonDirectory.Core.Domain.Entities.Person.VOs;

/// <summary>
/// Person name part (first/last). Validated:
///  - 2..50 chars
///  - only Georgian OR only Latin letters (not mixed)
/// </summary>
public sealed class PersonName
{
    private static readonly Regex Latin    = new(@"^[A-Za-z]+$", RegexOptions.Compiled);
    private static readonly Regex Georgian = new(@"^[\u10A0-\u10FF\u2D00-\u2D2F]+$", RegexOptions.Compiled);

    public string Value { get; }
    private PersonName(string value) => Value = value;

    public static PersonName Create(string value, string fieldKey)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Person.Name.Required", fieldKey);
        var v = value.Trim();
        if (v.Length < 2 || v.Length > 50)
            throw new DomainException("Person.Name.Length", fieldKey);
        if (!Latin.IsMatch(v) && !Georgian.IsMatch(v))
            throw new DomainException("Person.Name.Alphabet", fieldKey);
        return new PersonName(v);
    }

    public override string ToString() => Value;
}