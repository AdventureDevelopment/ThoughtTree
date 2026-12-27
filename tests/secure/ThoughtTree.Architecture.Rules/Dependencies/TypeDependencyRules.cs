using System.Text.RegularExpressions;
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
    private const string CompositionRoots = @"^(Program|ThoughtTree\.Client\.Trial\.Registration)(\W.*)?$";
    private const string LogFolder = "Diagnostics";
    private const string LayoutFolder = "Layout";

    private const string AnythingTheLogMayNotUse =
        $@"^ThoughtTree\.(?!Client\.(App\.)?({LogFolder}\b|[A-Za-z0-9`+]+$)|Client\.{LayoutFolder}\.)";

    [Fact]
    [Trait("ADR", "ADR-054")]
    public void All_source_assemblies_are_loaded()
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

    [Theory]
    [Trait("ADR", "ADR-053")]
    [Trait("ADR", "ADR-041")]
    [InlineData(ClientAppProject, @"App\.")]
    [InlineData(TrialAppProject, @"Trial\.App\.")]
    public void Client_application_layer_uses_neither_ui_nor_browser(string project, string own)
    {
        var forbidden =
            $@"^(ThoughtTree\.Client\.(?!{own})|ThoughtTree\.Server\.|Microsoft\.AspNetCore\.|Microsoft\.JSInterop\.|System\.Runtime\.InteropServices\.JavaScript\.)";

        Types().That().ResideInAssembly(Load(project))
            .Should().FollowCustomCondition(UsesNoTypeMatching(forbidden), "use neither UI, server nor browser")
            .Because("ADR-053: dependencies point inwards; ADR-041: Client.App is plain C# without Razor or browser dependencies")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Theory]
    [Trait("ADR", "ADR-053")]
    [InlineData(ClientProject)]
    [InlineData(TrialProject)]
    public void Client_never_uses_domain(string project)
    {
        Types().That().ResideInAssembly(Load(project))
            .Should().FollowCustomCondition(UsesNoTypeMatching(DomainTypes), "not use Domain")
            .Because("ADR-053: the UI binds only to view models of the application layer")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Theory]
    [Trait("ADR", "ADR-053")]
    [Trait("ADR", "ADR-054")]
    [InlineData(ClientProject, ClientAdapters)]
    [InlineData(TrialProject, TrialAdapters)]
    public void Ui_uses_neither_adapters_nor_contracts(string project, string adapters)
    {
        Types().That().ResideInAssembly(Load(project))
            .And().DoNotResideInNamespaceOrBelow(adapters)
            .And().DoNotHaveFullNameMatching(CompositionRoots)
            .Should().FollowCustomCondition(UsesNoTypeMatching($@"^({Escape(adapters)}|ThoughtTree\.Contracts)\."), "use neither adapters nor Contracts")
            .Because("ADR-053: the UI references Application only; ADR-054: UI does not use browser adapters directly (the composition root wires them)")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-052")]
    public void Readers_of_untrusted_files_use_no_use_case()
    {
        var allowed = Repository.ListedLines("eng", "untrusted-readers.txt").ToList();
        var anythingElse = $"^(?!{string.Join('|', allowed.Select(entry => entry.EndsWith('.') ? Escape(entry) : Escape(entry) + "$"))}){Escape(RootNamespace)}";
        Types().That().ResideInNamespace(allowed[0].TrimEnd('.'))
            .Should().FollowCustomCondition(UsesNoTypeMatching(anythingElse), "use only what eng/untrusted-readers.txt lists")
            .Because("ADR-052: a file is untrusted input, so what reads it cannot reach stored data or a use case")
            .ShouldHold();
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

    [Theory]
    [Trait("ADR", "ADR-042")]
    [InlineData(ClientProject, ClientAdapters)]
    [InlineData(TrialProject, TrialAdapters)]
    public void Javascript_interop_only_in_the_adapters_namespace(string project, string adapters)
    {
        Types().That().ResideInAssembly(Load(project)).And().DoNotResideInNamespaceOrBelow(adapters)
            .Should().FollowCustomCondition(UsesNoTypeMatching(BrowserInterop), "not use JavaScript interop")
            .Because($"ADR-042: IJSRuntime and JavaScript interop only in {adapters}")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    [Fact]
    [Trait("ADR", "ADR-042")]
    [Trait("ADR", "ADR-027")]
    public void Javascript_interop_not_outside_the_client()
    {
        Types().That().ResideInAssembly(Load(DomainProject), Load(ContractsProject), Load(ClientAppProject), Load(TrialAppProject), Load(ServerCoreProject), Load(ServerProject))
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

    private static string[] LogFolders() => [$"src/{ClientAppProject}/{LogFolder}", $"src/{ClientProject}/{LogFolder}"];

    private static IEnumerable<string> FeatureFolders() =>
        new[] { ClientAppProject, ClientProject }.SelectMany(project => Directory.EnumerateDirectories(Repository.PathOf("src", project)))
            .Select(folder => Path.GetFileName(folder)).Where(folder => char.IsAsciiLetterUpper(folder[0]) && folder is not (LogFolder or LayoutFolder)).Distinct();

    private static string Escape(string name) => name.Replace(".", @"\.", StringComparison.Ordinal);
}
