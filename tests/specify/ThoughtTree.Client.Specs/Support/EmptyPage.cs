using System.Reflection;
using ThoughtTree.Client.SpecHost;

namespace ThoughtTree.Client.Specs.Support;

public class EmptyPage : DispatchProxy
{
    public static LoadedState FirstStart { get; } = new((string?)null);

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) => FirstStart;
}
