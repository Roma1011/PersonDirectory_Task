namespace PersonDirectory.Core.Exceptions;

public sealed class NotFoundException : DomainException
{
    public NotFoundException(string resourceKey, params object[] args) : base(resourceKey, args)
    {
    }
}