using LambdaTale;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Specs.Outline;

namespace ThoughtTree.Domain.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-078")]
public sealed class ExportingSpecs
{
    [Scenario]
    public void An_export_names_the_highest_clock_received_from_each_device()
    {
        Projector log = default!;
        ExportPoint seen = default!;

        "Given a tree with changes from the laptop up to clock 7 and from the phone up to clock 5"
            .x(() => log = Projector.Empty
                .AddRange(new Log().Create(1, "ideas", "Ideas").Rename(7, "ideas", "Ideas and plans").Events)
                .AddRange(new Log(Log.Phone).ChangeNote(3, "ideas", "First").ChangeNote(5, "ideas", "Second").Events));

        "When the user exports 'Ideas and plans'"
            .x(() => seen = Exported(log).Seen);

        "Then the export has seen the laptop up to clock 7 and the phone up to clock 5"
            .x(() =>
            {
                seen.HighestClockOf(new DeviceId(Log.Laptop)).ShouldBe(new EventClock(7));
                seen.HighestClockOf(new DeviceId(Log.Phone)).ShouldBe(new EventClock(5));
            });

        "And it has seen nothing of a device the tree has no events from"
            .x(() => seen.HighestClockOf(new DeviceId(Log.Tablet)).ShouldBeNull());
    }

    [Scenario]
    public void An_export_changes_nothing_in_the_tree()
    {
        Projector log = default!;
        var before = "";

        "Given 'Ideas' with the child 'Draft'"
            .x(() =>
            {
                log = Projector.Empty.AddRange(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Events);
                before = TreeText.Full(log.Tree);
            });

        "When the user exports 'Ideas'"
            .x(() => log = log.Add(Exported(log)));

        "Then the tree is the same as before"
            .x(() => TreeText.Full(log.Tree).ShouldBe(before));
    }

    [Scenario]
    public void An_export_of_an_item_the_tree_does_not_have_is_reported()
    {
        Projector log = default!;

        "Given a tree without the item 'ideas'"
            .x(() => log = Projector.Empty);

        "When an export of 'ideas' arrives"
            .x(() => log = log.Add(Exported(log)));

        "Then it is reported as an event for an unknown item"
            .x(() => log.Tree.Anomalies.Select(report => report.Kind).ShouldBe([AnomalyKind.UnknownItem]));
    }

    [Scenario]
    public void D_180_The_latest_export_of_an_item_is_the_one_with_the_highest_clock()
    {
        Projector log = default!;

        "Given 'Ideas', and an export of it as Markdown"
            .x(() =>
            {
                log = Projector.Empty.AddRange(new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading").Events);
                log = log.Add(Exported(log));
            });

        "When the user exports it as OPML"
            .x(() => log = log.Add(Exported(log, ExportFormat.Opml)));

        "Then its latest export is OPML"
            .x(() => log.LatestExportOf(Log.Id("ideas"))?.Format.ShouldBe(ExportFormat.Opml));

        "And 'Reading' has no export"
            .x(() => log.LatestExportOf(Log.Id("reading")).ShouldBeNull());
    }

    [Scenario]
    public void D_180_A_device_knows_whether_it_has_exported_before()
    {
        Projector log = default!;

        "Given a tree with 'Ideas'"
            .x(() => log = Projector.Empty.AddRange(new Log().Create(1, "ideas", "Ideas").Events));

        "When the laptop exports 'Ideas'"
            .x(() => log = log.Add(Exported(log)));

        "Then the laptop has exported and the phone has not"
            .x(() =>
            {
                log.HasExportFrom(new DeviceId(Log.Laptop)).ShouldBeTrue();
                log.HasExportFrom(new DeviceId(Log.Phone)).ShouldBeFalse();
            });
    }

    private static ItemExported Exported(Projector log, ExportFormat format = ExportFormat.Markdown)
    {
        var clock = HybridClock.Next(DateTimeOffset.UnixEpoch, log.HighestClock);
        var stamp = new Stamp(new EventId($"export-{clock.Value}"), new DeviceId(Log.Laptop), clock, new ActionId($"export-{clock.Value}"));
        return OutlineCommands.Export(stamp, Log.Id("ideas"), format, log.Seen());
    }
}
