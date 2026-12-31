using CsCheck;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Domain.Properties.Export;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-002")]
[Trait("ADR", "ADR-078")]
public sealed class PastExportsProperties
{
    private const int EventsArrivingAgain = 3;

    [Fact]
    public void Events_taken_in_any_pieces_and_order_and_some_of_them_again_give_the_exports_of_the_whole_log()
    {
        Gen.Select(HistoryGen.HistoryAndShuffle, Gen.Int[1, 8].List[1, 10]).SampleFixed(sample =>
        {
            var (history, pieceSizes) = sample;
            var log = Projector.Empty;
            var past = PastExports.Empty;
            foreach (var piece in InPieces([.. history.Shuffled, .. history.Shuffled.Take(EventsArrivingAgain)], pieceSizes))
            {
                var before = log;
                log = before.AddRange(piece);
                past = past.After(log.ChangeSince(before));
            }

            AnswersOf(past).ShouldBe(AnswersIn(history.Events));
        });
    }

    [Fact]
    [Trait("ADR", "ADR-089")]
    public void Past_exports_print_only_how_many_there_are()
    {
        var exported = new ItemExported(new EventId("e1"), new DeviceId("d"), new EventClock(1), new ActionId("a1"), new ItemId("n"), ExportFormat.Markdown, Projector.Empty.Seen());
        var log = Projector.Empty.Add(exported);

        PastExports.Empty.ToString().ShouldBe("Past exports of 0 items from 0 devices");
        PastExports.Empty.After(log.ChangeSince(Projector.Empty)).ToString().ShouldBe("Past exports of 1 items from 1 devices");
    }

    private static IEnumerable<IEnumerable<TreeEvent>> InPieces(TreeEvent[] events, List<int> sizes)
    {
        var start = 0;
        for (var piece = 0; start < events.Length; piece++)
        {
            var end = start + sizes[piece % sizes.Count];
            yield return events.Take(start..end);
            start = end;
        }
    }

    private static List<string> AnswersOf(PastExports past) =>
        Answers(item => past.LatestExportOf(item)?.EventId, past.HasExportFrom);

    private static List<string> AnswersIn(TreeEvent[] history)
    {
        var exports = history.OfType<ItemExported>().OrderBy(EventKey.Of, EventKey.Comparer).ToList();
        return Answers(item => exports.LastOrDefault(exported => exported.ItemId == item)?.EventId, device => exports.Exists(exported => exported.DeviceId == device));
    }

    private static List<string> Answers(Func<ItemId, EventId?> latestExportOf, Func<DeviceId, bool> hasExportFrom) =>
    [
        .. Enumerable.Range(0, HistoryGen.ItemPool).Select(HistoryGen.Item).Select(item => $"{item} {latestExportOf(item)}"),
        .. HistoryGen.Devices.Select(device => $"{device} {hasExportFrom(new DeviceId(device))}"),
    ];
}
