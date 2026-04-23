using System.Runtime.CompilerServices;

[assembly:InternalsVisibleTo("PersonDirectory.Infrastructure")]

namespace PersonDirectory.Core;

public static class DomainAssembly
{
    public static readonly System.Reflection.Assembly Reference = typeof(DomainAssembly).Assembly;
}