using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Properties.Diagnostics;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-051")]
public sealed class TreeEventWordRules
{
    [Fact]
    public void Every_kind_of_tree_event_has_a_line_of_its_own_in_the_app_log()
    {
        var kinds = typeof(TreeEvent).Assembly.GetTypes().Where(type => type.IsSubclassOf(typeof(TreeEvent)) && !type.IsAbstract).ToList();

        kinds.ShouldNotBeEmpty();
        LinesOf(kinds, Features.All).ShouldBeUnique();
    }

    [Fact]
    public void An_event_whose_feature_brings_no_line_is_found() =>
        Should.Throw<KeyNotFoundException>(() => LinesOf([typeof(PlantedEvent)], Features.All)).Message.ShouldContain(nameof(PlantedEvent));

    [Fact]
    public void An_event_whose_feature_brings_its_line_has_one() =>
        LinesOf([typeof(PlantedEvent)], [new PlantedFeature("item.plant")]).ShouldBe(["item.plant"]);

    [Fact]
    public void Two_events_with_the_same_line_are_found() =>
        Should.Throw<ShouldAssertException>(() => LinesOf([typeof(ItemMoved), typeof(PlantedEvent)], [new PlantedFeature("item.move")]).ShouldBeUnique());

    private static IReadOnlyList<string> LinesOf(IReadOnlyList<Type> kinds, IReadOnlyList<IAppPart> features)
    {
        using var app = new ServiceCollection().AddAppStore(features).BuildServiceProvider();
        var lines = app.GetRequiredService<TreeLines>();
        return [.. kinds.Select(kind => lines.Of(kind).ToString())];
    }

    private sealed record PlantedEvent(EventId EventId, DeviceId DeviceId, EventClock Clock, ActionId ActionId, ItemId ItemId)
        : RecordedFact(EventId, DeviceId, Clock, ActionId, ItemId);

    private sealed class PlantedFeature : IAppPart
    {
        private readonly string line;

        public PlantedFeature(string line) => this.line = line;

        public void Register(PartsRegistry parts) => parts.Brings(EventInTheLog.Of<PlantedEvent>(CommandName.Of(this.line)));
    }
}
