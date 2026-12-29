using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;

namespace ThoughtTree.Architecture.Rules.Support;

internal static class SourceArchitecture
{
    public static ArchUnitNET.Domain.Architecture Instance { get; } = new ArchLoader()
        .LoadAssemblies(SourceProjects.All.Select(Load).ToArray())
        .Build();

    public static ArchUnitNET.Domain.Architecture ArchitectureOf(System.Reflection.Assembly assembly) => new ArchLoader().LoadAssemblies(assembly).Build();

    public static System.Reflection.Assembly Load(string project) => System.Reflection.Assembly.Load(project);

    public static void ShouldHold(this IArchRule rule)
    {
        var results = rule.Evaluate(Instance).ToList();
        var violations = results.Where(result => !result.Passed).Select(result => result.Description).ToList();

        violations.ShouldBeEmpty(rule.Description);
    }
}
