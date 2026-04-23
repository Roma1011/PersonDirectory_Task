namespace PersonDirectory.Core.Exceptions;

/// <summary>
/// Domain rule violation. Message is a *resource key* (not a localized string),
/// so the EntryPoint layer can translate using the request's culture.
/// </summary>
public class DomainException : Exception
{
    public string   ResourceKey { get; }
    public object[] Args        { get; }

    public DomainException(string resourceKey, params object[] args) : base(resourceKey)
    {
        ResourceKey = resourceKey;
        Args = args;
    }
}