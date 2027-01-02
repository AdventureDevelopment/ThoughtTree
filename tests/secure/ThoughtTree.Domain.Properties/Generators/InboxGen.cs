using CsCheck;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Properties.Generators;

internal static class InboxGen
{
    private static readonly Gen<TreeInboxSet[]> Markings = Gen.Select(Gen.Int[0, HistoryGen.ItemPool - 1], Gen.Int[0, HistoryGen.Devices.Count - 1], Gen.Long[1, 12],
        (item, device, time) => (item, device, time)).List[1, 3].Select(drafts => drafts.Select(Marking).ToArray());

    public static readonly Gen<(DomainEvent[] Events, DomainEvent[] Shuffled)> HistoryWithMarkings =
        Gen.Select(HistoryGen.History, Markings, (history, markings) => history.Concat(markings).ToArray())
            .SelectMany(history => Gen.Shuffle(history.ToArray()), (history, shuffled) => (history, shuffled));

    private static TreeInboxSet Marking((int Item, int Device, long Time) draft, int index) =>
        new(new EventId($"inbox-{index}"), new DeviceId(HistoryGen.Devices[draft.Device]), new EventClock(draft.Time), new ActionId($"inbox-{index}"), HistoryGen.Item(draft.Item));
}
