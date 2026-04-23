using Microsoft.Extensions.Localization;
using PersonDirectory.Core.UseCase.Ports.Driven.Localization;

namespace PersonDirectory.Infrastructure.Adapters.Driven.Localization;

[Singleton]
public sealed class ResxLocalizer : ILocalizer
{
    private readonly IStringLocalizer _inner;
    public ResxLocalizer(IStringLocalizerFactory factory)
        => _inner = factory.Create("Messages", typeof(PersonDirectory.Core.DomainAssembly).Assembly.GetName().Name!);

    public string this[string key, params object[] args]
    {
        get
        {
            var s = args is { Length: > 0 } ? _inner[key, args] : _inner[key];
            return s.ResourceNotFound ? key : s.Value;
        }
    }
}

