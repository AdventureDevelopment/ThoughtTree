using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ThoughtTree.Architecture.Rules.Support;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using static ThoughtTree.Architecture.Rules.Support.DependencyConditions;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
public sealed class TypeDependencyRules
{
    private const string BrowserInterop = @"^(Microsoft\.JSInterop|System\.Runtime\.InteropServices\.JavaScript)\.";
    private const string AspNetCore = @"^Microsoft\.AspNetCore\.";
    private const string RootNamespace = "ThoughtTree.";
    private const string DomainTypes = @"^ThoughtTree\.Domain\.";
    private const string LogFolder = "Diagnostics";
    private const string LayoutFolder = "Layout";
    private const string GraphUses = "graph-uses.txt";
    private const string Separator = " :: ";

    private const string AnythingTheLogMayNotUse =
        $@"^ThoughtTree\.(?!Client\.(App\.)?({LogFolder}\b|[A-Za-z0-9`+]+$)|Client\.{LayoutFolder}\.)";

    [Fact]
    [Trait("ADR", "ADR-054")]
    public void All_six_source_assemblies_are_loaded()
    {
        Instance.Assemblies.Select(assembly => assembly.Name.Split(',')[0]).Order(StringComparer.Ordinal)
            .ShouldBe(All.Order(StringComparer.Ordinal));
    }

    private const string CompositionRootsAndGeneratedTypes =
        @"^(Program|<.*|Microsoft\.CodeAnalysis\..*|System\.Runtime\.CompilerServices\..*|Microsoft\.Extensions\.[A-Za-z.]*\.Embedded\..*)";

    [Theory]
    [Trait("ADR", "ADR-054")]
    [MemberData(nameof(SourceNames))]
    public void Every_type_lives_in_the_namespace_of_its_project(string project)
    {
        var otherProjects = string.Join('|', All.Where(other => other != project && !project.StartsWith(other + ".", StringComparison.Ordinal)).Select(Escape));
        Types().That().ResideInAssembly(Load(project))
            .And().DoNotHaveFullNameMatching(CompositionRootsAndGeneratedTypes)
            .Should().ResideInNamespaceMatching($@"^{Escape(project)}(\..*)?$")
            .AndShould().NotResideInNamespaceMatching($@"^({otherProjects})(\..*)?$")
            .Because("ADR-054: layers and features are separated by namespace inside each project")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Theory]
    [Trait("ADR", "ADR-027")]
    [InlineData(ServerProject)]
    [InlineData(ServerCoreProject)]
    public void Server_types_do_not_use_domain(string project)
    {
        Types().That().ResideInAssembly(Load(project))
            .Should().FollowCustomCondition(UsesNoTypeMatching(DomainTypes), "not use Domain")
            .Because("ADR-027: the server shares only Contracts with the client")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-053")]
    [Trait("ADR", "ADR-027")]
    public void Domain_types_depend_on_nothing_outside_domain()
    {
        const string forbidden =
            @"^(ThoughtTree\.(?!Domain\.)|Microsoft\.AspNetCore\.|Microsoft\.JSInterop\.|System\.Runtime\.InteropServices\.JavaScript\.|System\.Net\.|System\.IO\.)"
            + @"|^(System\.Threading\.Tasks\.(Task|ValueTask)(`1)?|System\.Collections\.Generic\.IAsyncEnumerable`1|System\.Console|System\.Environment)$";

        Types().That().ResideInAssembly(Load(DomainProject))
            .Should().FollowCustomCondition(UsesNoTypeMatching(forbidden), "depend on nothing outside Domain and the pure base library")
            .Because("ADR-053: Domain depends on nothing; ADR-027: no browser, interop, storage, network or async I/O")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-053")]
    [Trait("ADR", "ADR-041")]
    public void Client_application_layer_uses_neither_ui_nor_browser()
    {
        const string forbidden =
            @"^(ThoughtTree\.Client\.(?!App\.)|ThoughtTree\.Server\.|Microsoft\.AspNetCore\.|Microsoft\.JSInterop\.|System\.Runtime\.InteropServices\.JavaScript\.)";

        Types().That().ResideInAssembly(Load(ClientAppProject))
            .Should().FollowCustomCondition(UsesNoTypeMatching(forbidden), "use neither UI, server nor browser")
            .Because("ADR-053: dependencies point inwards; ADR-041: Client.App is plain C# without Razor or browser dependencies")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-053")]
    public void Client_never_uses_domain()
    {
        Types().That().ResideInAssembly(Load(ClientProject))
            .Should().FollowCustomCondition(UsesNoTypeMatching(DomainTypes), "not use Domain")
            .Because("ADR-053: the UI binds only to view models of the application layer")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-053")]
    [Trait("ADR", "ADR-054")]
    public void Ui_uses_neither_adapters_nor_contracts()
    {
        Types().That().ResideInAssembly(Load(ClientProject))
            .And().DoNotResideInNamespaceOrBelow(ClientAdapters)
            .And().DoNotHaveFullNameMatching(@"^Program(\W.*)?$")
            .Should().FollowCustomCondition(UsesNoTypeMatching(@"^(ThoughtTree\.Client\.Adapters|ThoughtTree\.Contracts)\."), "use neither adapters nor Contracts")
            .Because("ADR-053: the UI references Application only; ADR-054: UI does not use browser adapters directly (the composition root wires them)")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-052")]
    public void Readers_of_untrusted_files_use_no_use_case()
    {
        var allowed = Repository.ListedLines("eng", "untrusted-readers.txt").ToList();
        Types().That().ResideInNamespace(allowed[0].TrimEnd('.'))
            .Should().FollowCustomCondition(UsesNoTypeMatching(AnythingElseThan(allowed)), "use only what eng/untrusted-readers.txt lists")
            .Because("ADR-052: a file is untrusted input, so what reads it cannot reach stored data or a use case")
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-109")]
    public void The_graph_knows_no_feature()
    {
        var listed = Repository.ListedLines("eng", GraphUses).ToList();

        TypesBelow(listed[0], Instance).ShouldNotBeEmpty();
        UnlistedUses(listed, Instance).ShouldBeEmpty($"ADR-109: a feature may use the graph, the graph no feature; what it may use is in eng/{GraphUses}");
    }

    [Fact]
    [Trait("ADR", "ADR-109")]
    public void Every_listed_use_of_a_feature_by_the_graph_still_exists() =>
        StaleUses(Repository.ListedLines("eng", GraphUses).ToList(), Instance).ShouldBeEmpty($"remove stale lines from eng/{GraphUses}");

    [Fact]
    [Trait("ADR", "ADR-109")]
    public void A_use_of_a_feature_is_found_and_a_stale_line_too()
    {
        const string planted = "ThoughtTree.Architecture.Rules.Dependencies.PlantedFolders";
        string[] listed =
        [
            $"{planted}.Soil.",
            $"{planted}.Weather.",
            $"{planted}.Soil.ListedUser :: {planted}.Harvest.Basket",
            $"{planted}.Soil.FormerUser :: {planted}.Harvest.Basket",
        ];

        UnlistedUses(listed, PlantedArchitecture.Load()).ShouldBe(
        [
            $"{planted}.Soil.ListedUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.FieldUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.PatternUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.LambdaUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.ListUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.OuterUser :: {planted}.Harvest.Crop",
            $"{planted}.Soil.Deep.DeepUser :: {planted}.Harvest.Crop",
        ], ignoreOrder: true);
        StaleUses(listed, PlantedArchitecture.Load()).ShouldBe([listed[^1]]);
    }

    [Fact]
    [Trait("ADR", "ADR-053")]
    public void Ui_source_files_name_no_contracts_even_where_only_a_constant_is_used()
    {
        var adapters = $"src/{ClientProject}/{ClientAdapters.Split('.')[^1]}/";
        var offenders = Repository.Files($"src/{ClientProject}", "*.cs").Concat(Repository.Files($"src/{ClientProject}", "*.razor"))
            .Where(file => !Repository.Relative(file).StartsWith(adapters, StringComparison.Ordinal) && File.ReadAllText(file).Contains(ContractsProject, StringComparison.Ordinal))
            .Select(Repository.Relative);

        offenders.ShouldBeEmpty("ADR-053: the UI references Application only; the compiler copies a constant, so the assembly does not show it");
    }

    [Fact]
    [Trait("ADR", "ADR-042")]
    public void Javascript_interop_only_in_the_adapters_namespace()
    {
        Types().That().ResideInAssembly(Load(ClientProject)).And().DoNotResideInNamespaceOrBelow(ClientAdapters)
            .Should().FollowCustomCondition(UsesNoTypeMatching(BrowserInterop), "not use JavaScript interop")
            .Because($"ADR-042: IJSRuntime and JavaScript interop only in {ClientAdapters}")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-042")]
    [Trait("ADR", "ADR-027")]
    public void Javascript_interop_not_outside_the_client()
    {
        Types().That().ResideInAssembly(Load(DomainProject), Load(ContractsProject), Load(ClientAppProject), Load(ServerCoreProject), Load(ServerProject))
            .Should().FollowCustomCondition(UsesNoTypeMatching(BrowserInterop), "not use JavaScript interop")
            .Because("ADR-042: every browser API is reached through a C# interface implemented in the client adapters")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-040")]
    public void Server_core_does_not_use_aspnet_core()
    {
        Types().That().ResideInAssembly(Load(ServerCoreProject))
            .Should().FollowCustomCondition(UsesNoTypeMatching(AspNetCore), "not use ASP.NET Core")
            .Because("ADR-040: the simulation uses the real server logic directly, without HTTP")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-054")]
    public void Endpoints_do_not_use_stores_directly()
    {
        Types().That().ResideInNamespaceOrBelow(ServerEndpoints)
            .Should().FollowCustomCondition(UsesNoTypeMatching($@"^{Escape(ServerStores)}\."), "not use stores")
            .Because("ADR-054: endpoints go through Server.Core ports, not through stores")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Theory]
    [Trait("ADR", "ADR-054")]
    [InlineData(ClientAppProject)]
    [InlineData(ClientProject)]
    public void The_log_knows_no_feature(string project)
    {
        Types().That().ResideInNamespaceOrBelow($"{project}.{LogFolder}")
            .Should().FollowCustomCondition(UsesNoTypeMatching(AnythingTheLogMayNotUse), "use only their own folder, the project roots and the layout")
            .Because("the log is infrastructure and each feature owns what it logs (docs/architecture.md section 8, App log)")
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-054")]
    public void The_log_s_source_files_name_no_feature_even_where_only_a_constant_is_used()
    {
        var forbidden = new Regex($@"{AnythingTheLogMayNotUse.Replace("^", @"\b", StringComparison.Ordinal).Replace("$", @"\b(?!\.)", StringComparison.Ordinal)}|(?<![\w.])({string.Join('|', FeatureFolders())})\.[A-Z]");
        var offenders = LogFolders().SelectMany(folder => Repository.Files(folder, "*.cs").Concat(Repository.Files(folder, "*.razor")))
            .Select(file => $"{Repository.Relative(file)}: {forbidden.Match(File.ReadAllText(file)).Value}")
            .Where(found => !found.EndsWith(": ", StringComparison.Ordinal));

        offenders.ShouldBeEmpty("the log is infrastructure (docs/architecture.md section 8, App log); the compiler copies a constant, so the assembly does not show it");
    }

    public static TheoryData<string> SourceNames() => [.. All];

    private static IEnumerable<string> UnlistedUses(IReadOnlyList<string> listed, ArchUnitNET.Domain.Architecture architecture) =>
        UsesOfAnythingElse(listed, architecture).Except(listed);

    private static IEnumerable<string> StaleUses(IReadOnlyList<string> listed, ArchUnitNET.Domain.Architecture architecture) =>
        listed.Where(IsSingleUse).Except(UsesOfAnythingElse(listed, architecture));

    private static IEnumerable<string> UsesOfAnythingElse(IReadOnlyList<string> listed, ArchUnitNET.Domain.Architecture architecture)
    {
        var anythingElse = new Regex(AnythingElseThan(listed.Where(line => !IsSingleUse(line))), RegexOptions.CultureInvariant);
        return TypesBelow(listed[0], architecture)
            .SelectMany(user => user.Dependencies.Select(dependency => dependency.Target.FullName).Where(used => anythingElse.IsMatch(used))
                .Select(used => $"{OutermostTypeOf(user.FullName)}{Separator}{OutermostTypeOf(used)}"))
            .Distinct();
    }

    private static bool IsSingleUse(string line) => line.Contains(Separator, StringComparison.Ordinal);

    private static IEnumerable<IType> TypesBelow(string namespaceWithDot, ArchUnitNET.Domain.Architecture architecture) =>
        architecture.Types.Where(type => type.FullName.StartsWith(namespaceWithDot, StringComparison.Ordinal));

    private static string OutermostTypeOf(string name) => name.Split('+')[0];

    private static string AnythingElseThan(IEnumerable<string> allowed) =>
        $"^(?!{string.Join('|', allowed.Select(entry => entry.EndsWith('.') ? Escape(entry) : Escape(entry) + "$"))}){Escape(RootNamespace)}";

    private static string[] LogFolders() => [$"src/{ClientAppProject}/{LogFolder}", $"src/{ClientProject}/{LogFolder}"];

    private static IEnumerable<string> FeatureFolders() =>
        new[] { ClientAppProject, ClientProject }.SelectMany(project => Directory.EnumerateDirectories(Repository.PathOf("src", project)))
            .Select(folder => Path.GetFileName(folder)).Where(folder => char.IsAsciiLetterUpper(folder[0]) && folder is not (LogFolder or LayoutFolder)).Distinct();

    private static string Escape(string name) => name.Replace(".", @"\.", StringComparison.Ordinal);
}
