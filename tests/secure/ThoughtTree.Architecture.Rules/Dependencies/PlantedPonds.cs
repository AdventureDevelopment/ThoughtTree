using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Architecture.Rules.Dependencies.Ponds;

internal static class PlantedPonds
{
    public static void AddTo(IFeatureStates states)
    {
        states.Keep(new Still(0), static (pond, happened) => pond.After(happened));
        states.Keep(new KeptTwice(), static (pond, happened) => pond.After(happened));
        KeepForTheLog(states, new KeptTwice());
        states.Keep(new Waiting(), static (pond, happened) => pond.After(happened));
        states.Keep(new AskingAPort(null), static (pond, happened) => pond.After(happened));
        states.Keep(new ReadingTheClock(), static (pond, happened) => pond.After(happened));
        states.Keep(new ReachingThroughAHelper(), static (pond, happened) => pond.After(happened));
    }

    private static void KeepForTheLog<TState>(IFeatureStates states, TState empty)
        where TState : class
    {
        var keep = typeof(IFeatureStates).GetMethods().Single(method => method.GetParameters()[1].ParameterType.GetGenericArguments()[1].IsClass);
        keep.MakeGenericMethod(typeof(TState)).Invoke(states, [empty, null]);
    }
}

internal sealed record Still(int Ripples)
{
    public Still After(IAppEvent happened) => this with { Ripples = this.Ripples + 1 };
}

internal sealed record KeptTwice
{
    public KeptTwice After(IAppEvent happened) => this;
}

internal sealed record Waiting
{
    public Waiting After(IAppEvent happened)
    {
        Task.Yield();
        return this;
    }
}

internal interface IPump
{
    public void Start();
}

internal sealed record AskingAPort(IPump? Pump)
{
    public AskingAPort After(IAppEvent happened)
    {
        this.Pump?.Start();
        return this;
    }
}

internal sealed record ReadingTheClock
{
    public ReadingTheClock After(IAppEvent happened) => TimeProvider.System.GetUtcNow() > DateTimeOffset.MinValue ? this : new();
}

internal static class Gauge
{
    public static bool Exists() => File.Exists("gauge");
}

internal sealed record ReachingThroughAHelper
{
    public ReachingThroughAHelper After(IAppEvent happened) => Gauge.Exists() ? this : new();
}
