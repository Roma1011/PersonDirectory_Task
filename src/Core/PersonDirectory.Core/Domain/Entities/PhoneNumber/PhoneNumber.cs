using PersonDirectory.Core.Domain.Base;
using PersonDirectory.Core.Domain.Entities.PhoneNumber.Enums;
using PersonDirectory.Core.Exceptions;

namespace PersonDirectory.Core.Domain.Entities.PhoneNumber;

internal sealed class PhoneNumber : Entity<int>
{
    public PhoneType Type     { get; private set; }
    public string    Number   { get; private set; } = default!;
    public int       PersonId { get; private set; }

    private PhoneNumber()
    {
    }

    public PhoneNumber(PhoneType type, string number)
    {
        SetNumber(number);
        Type = type;
    }

    public void Update(PhoneType type, string number)
    {
        SetNumber(number);
        Type = type;
    }

    private void SetNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number) || number.Length < 4 || number.Length > 50)
            throw new DomainException("Person.Phone.Length");
        Number = number.Trim();
    }
}