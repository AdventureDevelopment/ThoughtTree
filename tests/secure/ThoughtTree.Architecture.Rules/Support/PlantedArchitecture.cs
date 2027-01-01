using ArchUnitNET.Loader;

namespace ThoughtTree.Architecture.Rules.Support;

internal static class PlantedArchitecture
{
    public static ArchUnitNET.Domain.Architecture Load() => new ArchLoader().LoadAssemblies(typeof(PlantedArchitecture).Assembly).Build();
}
