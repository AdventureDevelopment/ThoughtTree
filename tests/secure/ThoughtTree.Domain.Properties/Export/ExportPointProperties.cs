using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Domain.Properties.Export;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-078")]
public sealed class ExportPointProperties
{
    [Fact]
    public void An_export_point_holds_the_highest_clock_of_every_device_in_the_log()
    {
        HistoryGen.History.SampleFixed(history =>
        {
            var seen = Projector.Empty.AddRange(history).Seen();
            foreach (var device in HistoryGen.Devices.Select(device => new DeviceId(device)))
            {
                var clocks = history.Where(domainEvent => domainEvent.DeviceId == device).Select(domainEvent => (EventClock?)domainEvent.Clock);
                seen.HighestClockOf(device).ShouldBe(clocks.MaxBy(clock => clock?.Value));
            }
        });
    }

    [Fact]
    public void Devices_with_the_same_events_have_seen_the_same()
    {
        HistoryGen.HistoryAndShuffle.SampleFixed(histories =>
            Projector.Empty.AddRange(histories.Shuffled).Seen().ShouldBe(Projector.Empty.AddRange(histories.Events).Seen()));
    }

    [Fact]
    public void An_event_of_another_device_gives_another_export_point()
    {
        HistoryGen.History.SampleFixed(history =>
        {
            var log = Projector.Empty.AddRange(history);
            var ofAnother = new TreeLifecycleChanged(new EventId("another"), new DeviceId("another-device"), new EventClock(1), new ActionId("another"), Lifecycle.Live);
            log.Add(ofAnother).Seen().ShouldNotBe(log.Seen());
        });
    }

    [Fact]
    [Trait("ADR", "ADR-089")]
    public void An_export_point_prints_only_how_many_devices_it_names() =>
        Projector.Empty.Seen().ToString().ShouldBe("Export point of 0 devices");

    [Fact]
    public void A_history_with_exports_gives_the_tree_of_the_history_without_them()
    {
        HistoryGen.History.SampleFixed(history =>
        {
            var tree = Projection.Replay(history);
            var withoutExports = Projection.Replay(history.Where(domainEvent => domainEvent is not ItemExported));
            tree.VisibleOutline().ShouldBe(withoutExports.VisibleOutline());
        });
    }
}
