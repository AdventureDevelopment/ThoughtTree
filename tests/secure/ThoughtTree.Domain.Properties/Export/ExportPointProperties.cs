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
                var clocks = history.Where(treeEvent => treeEvent.DeviceId == device).Select(treeEvent => (EventClock?)treeEvent.Clock);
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
    public void A_history_with_exports_gives_the_tree_of_the_history_without_them()
    {
        HistoryGen.History.SampleFixed(history =>
        {
            var tree = Projection.Replay(history);
            var withoutExports = Projection.Replay(history.Where(treeEvent => treeEvent is not ItemExported));
            tree.VisibleOutline().ShouldBe(withoutExports.VisibleOutline());
        });
    }
}
