using System.Reflection;
using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Architecture.Rules.Support;

public class KeptStates : DispatchProxy
{
    private readonly List<(Type State, Type Kind)> kept = [];

    public static IReadOnlyList<Type> KindsOfEvents { get; } = typeof(IFeatureStates).GetMethods().Select(KindIn).ToList();

    public static IReadOnlyList<(Type State, Type Kind)> In(Action<IFeatureStates> features)
    {
        var states = Create<IFeatureStates, KeptStates>();
        features(states);
        return ((KeptStates)(object)states).kept;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        this.kept.Add((targetMethod!.GetGenericArguments().Single(), KindIn(targetMethod)));
        return null;
    }

    private static Type KindIn(MethodInfo keep) => keep.GetParameters()[1].ParameterType.GetGenericArguments()[1];
}
