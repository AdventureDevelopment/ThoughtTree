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
    public void A_listed_type_is_made_only_by_its_maker()
    {
        var listed = Repository.ListedLines(OnlyMakers).Select(line => line.Split(Separator)).ToList();

        listed.ShouldNotBeEmpty();
        listed.Select(entry => $"{entry[0]} by {string.Join(", ", MakersOf(entry[0]))}").ShouldBe(listed.Select(entry => $"{entry[0]} by {entry[1]}"), $"{OnlyMakers} names the one type that may make it");
    }

    [Fact]
    public void Every_maker_is_found() =>
        CompiledCalls.CallersOf(CompiledCalls.ConstructorOf(nameof(Yes)), ArchitectureOf(typeof(MakerRules).Assembly), typeof(MakerRules).Assembly)
            .Where(maker => maker != nameof(Yes))
            .ShouldBe([nameof(MakerByName), nameof(MakerInAnArgument), nameof(MakerInAChoice), nameof(MakerAfterAWait), nameof(MakerInAnInnerFunction)], ignoreOrder: true);

    private static IEnumerable<string> MakersOf(string type) =>
        All.SelectMany(project => CompiledCalls.CallersOf(CompiledCalls.ConstructorOf(type), SourceArchitecture.Instance, Load(project))).Where(maker => maker != type).Order(StringComparer.Ordinal);
}

internal sealed record Yes(string Said);

internal static class MakerByName
{
    public static Yes Make() => new Yes("");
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
