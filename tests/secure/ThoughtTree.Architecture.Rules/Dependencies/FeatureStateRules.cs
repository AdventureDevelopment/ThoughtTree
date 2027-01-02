using ArchUnitNET.Domain;
using ArchUnitNET.Domain.Dependencies;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ThoughtTree.Architecture.Rules.Support;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-104")]
public sealed class FeatureStateRules
{
    private const string KeepingAState = "Keep";

    private const string SearchingAnAssembly = "ScanAssemblies";

    private const string PartsFolder = ".Framework.Parts";

    private const string ContractsFolder = ".Framework.Contracts";

    private const string AnyFluxorType = "Fluxor.";

    private const string ReadingAState = "Fluxor.IState`1";

    private const string SmartMarker = "Fluxor.Blazor.Web.Components.FluxorComponent";

    private const string HearingEvents = "SubscribeToAction";

    private const string NoProject = "";

    private static readonly string PlantedProject = typeof(FeatureStateRules).Assembly.GetName().Name!;

    private static readonly string[] Rules = [nameof(FeatureStateRules), nameof(ComponentFetchRules)];

    private static readonly string[] ClientFolders = [$"src/{ClientAppProject}", $"src/{ClientProject}"];

    [Fact]
    public void Only_the_parts_of_the_framework_use_more_of_fluxor_than_reading_a_state() =>
        TypesThatUseFluxor(Instance, ClientProject, ClientAppProject, ClientProject)
            .ShouldBeEmpty("ADR-104: a feature reads its state through IState; whoever has the store, the dispatcher or a Fluxor feature could put back an earlier state; ADR-111: in the UI a component may carry the smart marker, and nothing else of its package");

    [Fact]
    public void A_type_that_uses_fluxor_outside_the_parts_is_found() =>
        TypesThatUseFluxor(PlantedArchitecture.Load(), PlantedProject, PlantedProject)
            .ShouldBe(
                [
                    nameof(Beds.StoreHolder), nameof(Beds.DispatcherHolder), nameof(Beds.FeatureHolder), nameof(Beds.StoreFinder), nameof(Beds.Framework.Contracts.IStateToRead),
                    nameof(Beds.EventKeeper), nameof(Beds.MarkedLayout), nameof(Beds.StarterOfTheStore),
                ],
                ignoreOrder: true);

    [Fact]
    public void The_smart_marker_outside_the_ui_is_found() =>
        TypesThatUseFluxor(PlantedArchitecture.Load(), NoProject, PlantedProject).ShouldContain(nameof(Beds.MarkedReader));

    [Fact]
    public void No_state_is_found_by_a_search_of_a_whole_assembly() =>
        ClientFolders.SelectMany(folder => Repository.Files(folder, "*.cs")).Where(file => SearchesAnAssembly(File.ReadAllText(file))).Select(Repository.Relative)
            .ShouldBeEmpty("ADR-104: the list of features names each state; a search would also find those of a feature that was taken off");

    [Theory]
    [InlineData("services.AddFluxor(options => options.ScanAssemblies(typeof(Garden).Assembly));", true)]
    [InlineData("services.AddFluxor(options => options.ScanTypes(typeof(Garden)));", false)]
    public void A_search_of_a_whole_assembly_is_found(string code, bool expected) => SearchesAnAssembly(code).ShouldBe(expected);

    [Fact]
    public void A_feature_s_rule_for_its_state_is_a_pure_function()
    {
        var rules = ClientFolders.SelectMany(folder => Repository.Files(folder, "*.cs")).SelectMany(file => RulesIn(File.ReadAllText(file))).ToList();

        rules.ShouldNotBeEmpty();
        rules.Where(rule => !IsPure(rule)).Select(rule => rule.ToString())
            .ShouldBeEmpty("ADR-104: write 'static (state, happened) => state.After(happened)'; the same event can reach the rule again when the state starts over");
    }

    [Theory]
    [InlineData("states.Keep(Garden.Empty, static (garden, happened) => garden.After(happened));", true)]
    [InlineData("states.Keep(Garden.Empty, (garden, happened) => garden.After(happened));", false)]
    [InlineData("states.Keep(Garden.Empty, this.After);", false)]
    [InlineData("states.Keep(Garden.Empty, static (garden, happened) => Counter.Next(garden));", false)]
    [InlineData("states.Keep(Garden.Empty, static (garden, happened) => garden.After(happened, Clock.Now));", false)]
    [InlineData("states.Keep(Garden.Empty, static (garden, happened) => { Log.Add(happened); return garden; });", false)]
    [InlineData("states.Keep<Garden>(Garden.Empty, this.After);", false)]
    public void A_rule_that_does_more_is_found(string code, bool pure) => RulesIn(code).Select(IsPure).ShouldBe([pure]);

    private static IEnumerable<string> TypesThatUseFluxor(ArchUnitNET.Domain.Architecture architecture, string projectOfTheUi, params string[] assemblies) =>
        architecture.Types
            .Where(type => assemblies.Contains(ProjectOf(type)) && !IsIn(PartsFolder, type) && !HoldsTheRules(type))
            .Where(type => type.Dependencies.Any(dependency => IsForbidden(dependency, type, projectOfTheUi)))
            .Select(type => type.Name);

    private static bool IsForbidden(ITypeDependency dependency, IType user, string projectOfTheUi) =>
        dependency.Target.FullName is var name && name.StartsWith(AnyFluxorType, StringComparison.Ordinal)
        && (IsIn(ContractsFolder, user) || !(name.StartsWith(ReadingAState, StringComparison.Ordinal) || (ProjectOf(user) == projectOfTheUi && IsOnlyTheMarker(dependency))));

    private static bool IsOnlyTheMarker(ITypeDependency dependency) =>
        dependency.Target.FullName == SmartMarker && !(dependency is MethodCallDependency call && call.TargetMember.Name.StartsWith(HearingEvents, StringComparison.Ordinal));

    private static string ProjectOf(IType type) => type.Assembly.Name.Split(',')[0];

    private static bool HoldsTheRules(IType type) => Rules.Any(rules => type.FullName.Contains(rules, StringComparison.Ordinal));

    private static bool IsIn(string folder, IType type) => $"{type.Namespace.FullName}.".Contains($"{folder}.", StringComparison.Ordinal);

    private static bool SearchesAnAssembly(string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<IdentifierNameSyntax>().Any(name => name.Identifier.ValueText == SearchingAnAssembly);

    private static IEnumerable<ExpressionSyntax> RulesIn(string code) =>
        CSharpSyntaxTree.ParseText(code).GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>()
            .Where(call => call.Expression is MemberAccessExpressionSyntax { Name.Identifier.ValueText: KeepingAState } && call.ArgumentList.Arguments.Count == 2)
            .Select(call => call.ArgumentList.Arguments[1].Expression);

    private static bool IsPure(ExpressionSyntax rule) =>
        rule is ParenthesizedLambdaExpressionSyntax { ExpressionBody: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax asked } } call } lambda
        && lambda.Modifiers.Any(SyntaxKind.StaticKeyword)
        && lambda.ParameterList.Parameters is [var state, var happened]
        && asked.Identifier.ValueText == state.Identifier.ValueText
        && call.ArgumentList.Arguments is [{ Expression: IdentifierNameSyntax handed }]
        && handed.Identifier.ValueText == happened.Identifier.ValueText;
}
