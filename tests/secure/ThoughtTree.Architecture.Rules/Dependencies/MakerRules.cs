using System.Reflection;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-041")]
public sealed class MakerRules
{
    private const string OnlyMakers = "eng/only-makers.txt";

    private const string MakersOfAFeature = "makers.txt";

    private const string PlantedMakers = "tests/secure/ThoughtTree.Architecture.Rules/Dependencies/PlantedMakers";

    private const string Separator = " :: ";

    [Fact]
    public void What_is_listed_is_made_only_by_its_maker()
    {
        var guarded = Repository.ListedLines(OnlyMakers).Select(type => new[] { type });
        var named = NamedIn("src").Select(line => line.Entry);

        WrongIn(Gathered([.. guarded, .. named]), SourceArchitecture.Instance, All.Select(Load).ToList()).ShouldBeEmpty($"{OnlyMakers} names what is guarded for all; a feature names its makers in {MakersOfAFeature} in its folder");
    }

    [Fact]
    public void No_feature_makes_itself_a_maker_beside_another() =>
        NamedTwice(NamedIn("src")).ShouldBeEmpty($"a second feature that has to make it needs a decision for all, not a line of its own in {MakersOfAFeature}");

    [Fact]
    public void A_feature_that_makes_itself_a_maker_beside_another_is_found() =>
        NamedTwice(NamedIn(PlantedMakers)).ShouldBe([$"{nameof(Yes)} is named in {PlantedMakers}/Garden/{MakersOfAFeature}, {PlantedMakers}/Pond/{MakersOfAFeature}"]);

    [Fact]
    public void A_wrong_maker_in_the_file_of_a_feature_is_found() =>
        WrongIn(Gathered(NamedIn($"{PlantedMakers}/Pond").Select(line => line.Entry)), ArchitectureOf(typeof(MakerRules).Assembly), [typeof(MakerRules).Assembly])
            .Single().ShouldEndWith($", not by {nameof(MakerByName)} alone");

    [Fact]
    public void Every_maker_is_found() =>
        CompiledCalls.CallersOf(CompiledCalls.ConstructorOf(nameof(Yes)), ArchitectureOf(typeof(MakerRules).Assembly), typeof(MakerRules).Assembly)
            .Where(maker => maker != nameof(Yes))
            .ShouldBe([nameof(MakerByName), nameof(MakerInAnArgument), nameof(MakerInAChoice), nameof(MakerAfterAWait), nameof(MakerInAnInnerFunction)], ignoreOrder: true);

    [Fact]
    public void Makers_are_gathered_and_a_guarded_type_nobody_may_make_stays_guarded() =>
        Gathered([["File"], ["Yes"], ["File", "Pond"], ["File", "Garden"]]).Select(entry => string.Join(" by ", entry)).ShouldBe(["File by Garden, Pond", "Yes by "]);

    [Fact]
    public void A_listed_type_with_another_maker_is_found() =>
        WrongIn([[nameof(Yes), nameof(MakerByName)], [$"{nameof(MakerByName)}.{nameof(MakerByName.Make)}", nameof(CallerOfAMaker)]], ArchitectureOf(typeof(MakerRules).Assembly), [typeof(MakerRules).Assembly])
            .Single().ShouldStartWith($"{nameof(Yes)} is made by {nameof(MakerAfterAWait)}, ");

    [Fact]
    public void Every_caller_of_a_listed_method_is_found() =>
        CompiledCalls.CallersOf(CallOf($"{nameof(MakerByName)}.{nameof(MakerByName.Make)}"), ArchitectureOf(typeof(MakerRules).Assembly), typeof(MakerRules).Assembly)
            .ShouldBe([nameof(CallerOfAMaker)]);

    private static IEnumerable<(string File, string[] Entry)> NamedIn(string folder) =>
        Repository.Files(folder, MakersOfAFeature).Select(Repository.Relative).SelectMany(file => Repository.ListedLines(file).Select(line => (file, line.Split(Separator))));

    private static IEnumerable<string> NamedTwice(IEnumerable<(string File, string[] Entry)> lines) =>
        lines.GroupBy(line => line.Entry[0], line => line.File).Select(named => (Made: named.Key, Files: named.Distinct().ToList())).Where(named => named.Files.Count > 1)
            .Select(named => $"{named.Made} is named in {string.Join(", ", named.Files)}");

    private static IEnumerable<string[]> Gathered(IEnumerable<string[]> lines) =>
        lines.GroupBy(line => line[0], line => line.ElementAtOrDefault(1)).Select(made => new[] { made.Key, string.Join(", ", made.OfType<string>().Order(StringComparer.Ordinal)) });

    private static IEnumerable<string> WrongIn(IEnumerable<string[]> listed, ArchUnitNET.Domain.Architecture architecture, IReadOnlyList<Assembly> assemblies) =>
        listed.Select(entry => (Made: entry[0], Maker: entry[1], Makers: string.Join(", ", MakersOf(entry[0], architecture, assemblies)))).Where(entry => entry.Makers != entry.Maker)
            .Select(entry => $"{entry.Made} is made by {entry.Makers}, not by {entry.Maker} alone");

    private static IEnumerable<string> MakersOf(string made, ArchUnitNET.Domain.Architecture architecture, IReadOnlyList<Assembly> assemblies) =>
        assemblies.SelectMany(assembly => CompiledCalls.CallersOf(CallOf(made), architecture, assembly)).Where(maker => maker != made).Order(StringComparer.Ordinal);

    private static string CallOf(string made) => made.Split('.') is [var type, var method] ? CompiledCalls.MethodOf(type, method) : CompiledCalls.ConstructorOf(made);
}

internal sealed record Yes(string Said);

internal static class MakerByName
{
    public static Yes Make() => new Yes("");
}

internal static class CallerOfAMaker
{
    public static Func<Yes> Later() => () => MakerByName.Make();
}

internal static class MakerInAnArgument
{
    public static string Make() => Told(new("yes"));

    private static string Told(Yes yes) => yes.Said;
}

internal static class MakerInAChoice
{
    public static Yes Make(Yes? given) => given ?? new("");
}

internal static class MakerAfterAWait
{
    public static async Task<Yes> MakeAsync(Task before)
    {
        await before;
        return new("");
    }
}

internal static class MakerInAnInnerFunction
{
    public static Func<string, Yes> Make() => said => new(said);
}

internal static class NoMaker
{
    public static string Read(Yes yes) => yes.Said;
}
