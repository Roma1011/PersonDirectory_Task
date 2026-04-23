namespace PersonDirectory.Core.UseCase.Ports.Driven.Localization;

[Singleton]
public interface ILocalizer
{
    string this[string key, params object[] args] { get; }
}
