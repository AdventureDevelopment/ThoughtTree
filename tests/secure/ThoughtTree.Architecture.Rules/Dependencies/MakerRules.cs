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

    private const string Separator = " :: ";

    [Fact]
    public void What_is_listed_is_made_only_by_its_maker()
    {
        var listed = Repository.ListedLines(OnlyMakers).Select(line => line.Split(Separator)).ToList();

        WrongIn(listed, SourceArchitecture.Instance, All.Select(Load).ToList()).ShouldBeEmpty($"{OnlyMakers} names the one type that may make it");
    }

    [Fact]
    public void Every_maker_is_found() =>
        CompiledCalls.CallersOf(CompiledCalls.ConstructorOf(nameof(Yes)), ArchitectureOf(typeof(MakerRules).Assembly), typeof(MakerRules).Assembly)
            .Where(maker => maker != nameof(Yes))
            .ShouldBe([nameof(MakerByName), nameof(MakerInAnArgument), nameof(MakerInAChoice), nameof(MakerAfterAWait), nameof(MakerInAnInnerFunction)], ignoreOrder: true);

    [Fact]
    public void A_listed_type_with_another_maker_is_found() =>
        WrongIn([[nameof(Yes), nameof(MakerByName)], [$"{nameof(MakerByName)}.{nameof(MakerByName.Make)}", nameof(CallerOfAMaker)]], ArchitectureOf(typeof(MakerRules).Assembly), [typeof(MakerRules).Assembly])
            .Single().ShouldStartWith($"{nameof(Yes)} is made by {nameof(MakerAfterAWait)}, ");

    [Fact]
    public void Every_caller_of_a_listed_method_is_found() =>
        CompiledCalls.CallersOf(CallOf($"{nameof(MakerByName)}.{nameof(MakerByName.Make)}"), ArchitectureOf(typeof(MakerRules).Assembly), typeof(MakerRules).Assembly)
            .ShouldBe([nameof(CallerOfAMaker)]);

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
