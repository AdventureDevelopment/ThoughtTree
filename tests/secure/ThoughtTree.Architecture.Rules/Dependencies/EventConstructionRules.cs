using static ArchUnitNET.Fluent.ArchRuleDefinition;
using static ThoughtTree.Architecture.Rules.Support.DependencyConditions;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

[Trait("Intent", "Secure")]
public sealed class EventConstructionRules
{
    [Theory]
    [Trait("ADR", "ADR-027")]
    [Trait("ADR", "ADR-053")]
    [InlineData(ClientAppProject)]
    [InlineData(TrialAppProject)]
    public void Client_application_layer_builds_no_domain_events(string project)
    {
        var eventTypes = Load(DomainProject).GetExportedTypes().Where(type => !type.IsAbstract && IsEvent(type))
            .Select(type => type.FullName!.Replace(".", @"\.", StringComparison.Ordinal)).ToList();
        eventTypes.ShouldNotBeEmpty();

        Types().That().ResideInAssembly(Load(project))
            .Should().FollowCustomCondition(CallsNoMethodMatching($@"^\S+ ({string.Join('|', eventTypes)})::\.ctor\("), "build no Domain events")
            .Because("ADR-027 and ADR-053: the command logic that decides which events a user action writes is in the Domain")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    private static bool IsEvent(Type type) =>
        type.BaseType is { } baseType && (baseType.Name.EndsWith("Event", StringComparison.Ordinal) || IsEvent(baseType));
}
