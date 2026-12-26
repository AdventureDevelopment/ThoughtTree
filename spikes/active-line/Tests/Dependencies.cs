using System.Text.RegularExpressions;
using ArchUnitNET.Loader;
using LineSpike.App.General;
using Shouldly;
using Xunit;
using Architecture = ArchUnitNET.Domain.Architecture;

namespace LineSpike.Tests;

/// Who knows whom, read from the compiled code; also writes the diagrams of the report.
public sealed class Dependencies
{
    private static readonly Architecture Built = new ArchLoader().LoadAssemblies(typeof(TreeStore).Assembly, typeof(Shell.Root).Assembly).Build();

    private static readonly Regex Home = new(@"^LineSpike\.(?<layer>App|Shell)\.(?<variant>[ABCD])(\.(?<module>\w+))?\.(?<type>\w+)");

    [Theory]
    [InlineData("A")]
    [InlineData("B")]
    [InlineData("C")]
    [InlineData("D")]
    public void No_two_parts_know_each_other_in_a_circle(string variant)
    {
        var edges = Uses(variant).Select(use => (From: use.FromModule, To: use.ToModule)).Distinct().ToList();
        edges.ShouldNotBeEmpty();
        Circles(edges).ShouldBeEmpty();
        Write(variant);
    }

    [Fact]
    public void A_planted_circle_is_found() => Circles([("a", "b"), ("b", "c"), ("c", "a")]).ShouldNotBeEmpty();

    private static List<string> Circles(List<(string From, string To)> edges)
    {
        var left = edges.ToList();
        while (left.RemoveAll(edge => !left.Exists(other => other.From == edge.To)) > 0)
        {
        }

        return [.. left.Select(edge => $"{edge.From} -> {edge.To}")];
    }

    private static List<(string From, string FromModule, string To, string ToModule)> Uses(string variant) =>
    [
        .. from type in Built.Types
           let @from = Home.Match(type.FullName)
           where @from.Success && @from.Groups["variant"].Value == variant && @from.Groups["layer"].Value == "App"
           from target in type.Dependencies.SelectMany(dependency => dependency.TargetGenericArguments.Select(argument => argument.Type.FullName).Append(dependency.Target.FullName))
           let to = Home.Match(target)
           where to.Success && Module(@from) != Module(to)
           group 0 by (From: @from.Groups["type"].Value, FromModule: Module(@from), To: to.Groups["type"].Value, ToModule: Module(to)) into one
           orderby one.Key
           select one.Key,
    ];

    /// What has no folder of its own is the start of the app.
    private static string Module(Match match) => match.Groups["module"].Success ? match.Groups["module"].Value : "Start";

    private static void Write(string variant)
    {
        var folder = Path.Combine(AppContext.BaseDirectory, "../../../../diagrams");
        Directory.CreateDirectory(folder);
        var uses = Uses(variant);
        var modules = uses.Where(use => use.From != "Entries").GroupBy(use => (use.FromModule, use.ToModule))
            .Select(group => $"    {group.Key.FromModule} -->|{string.Join("<br/>", group.Select(use => use.To).Distinct())}| {group.Key.ToModule}");
        File.WriteAllText(Path.Combine(folder, $"{variant}.mmd"), $"flowchart LR\n{string.Join("\n", modules)}\n");
        File.WriteAllLines(Path.Combine(folder, $"{variant}.types.txt"), uses.Select(use => $"{use.FromModule}.{use.From} -> {use.ToModule}.{use.To}"));
    }
}
