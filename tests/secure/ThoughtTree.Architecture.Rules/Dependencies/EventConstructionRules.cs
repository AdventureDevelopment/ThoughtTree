using static ArchUnitNET.Fluent.ArchRuleDefinition;
using static ThoughtTree.Architecture.Rules.Support.DependencyConditions;
using static ThoughtTree.Architecture.Rules.Support.SourceArchitecture;
using static ThoughtTree.Architecture.Rules.Support.SourceProjects;

namespace ThoughtTree.Architecture.Rules.Dependencies;

/// <summary>Only the Domain builds the events a user action writes; the application layer calls its commands (ADR-027, ADR-053).</summary>
[Trait("Intent", "Secure")]
public sealed class EventConstructionRules
{
    [Fact]
    [Trait("ADR", "ADR-027")]
    [Trait("ADR", "ADR-053")]
    public void Client_application_layer_builds_no_domain_events()
    {
        var eventTypes = Load(DomainProject).GetExportedTypes().Where(type => !type.IsAbstract && IsEvent(type))
            .Select(type => type.FullName!.Replace(".", @"\.", StringComparison.Ordinal)).ToList();
        eventTypes.ShouldNotBeEmpty();

        Types().That().ResideInAssembly(Load(ClientAppProject))
            .Should().FollowCustomCondition(CallsNoMethodMatching($@"^\S+ ({string.Join('|', eventTypes)})::\.ctor\("), "build no Domain events")
            .Because("ADR-027 and ADR-053: the command logic that decides which events a user action writes is in the Domain")
            .WithoutRequiringPositiveResults()
            .ShouldHold();
    }

    private static bool IsEvent(Type type) =>
        type.BaseType is { } baseType && (baseType.Name.EndsWith("Event", StringComparison.Ordinal) || IsEvent(baseType));
}
