using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Properties.Diagnostics;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class DomainEventWordRules
{
    [Fact]
    public void Every_kind_of_domain_event_has_a_line_of_its_own_in_the_app_log()
    {
        var kinds = typeof(DomainEvent).Assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(DomainEvent)) && !type.IsAbstract).ToList();

        kinds.ShouldNotBeEmpty();
        kinds.Select(kind => TreeLines.Of(kind).ToString()).ShouldBeUnique();
    }
}
