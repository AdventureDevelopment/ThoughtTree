using CsCheck;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Properties.Generators;

public static class HistoryGen
{
    public const int ItemPool = 6;

    private const int NeverCreated = ItemPool;
    private const int ScrambleStep = 7919;
    private const int ScrambleModulus = 10007;
    private const int TextWithoutTitleOrNote = 3;

    public static readonly IReadOnlyList<string> Devices =
    [
        "a0000000-0000-0000-0000-000000000001",
        "a0000000-0000-0000-0000-000000000002",
        "a0000000-0000-0000-0000-000000000003",
    ];

    private static readonly long[] Times = [1, 1, 2, 2, 3, 3, 4, 10, 4_000_000_000_000, long.MaxValue - 1];
    private static readonly int[] Afters = [-1, -1, 0, 0, 0, 1, 2, 3, 4, 5, NeverCreated];
    private static readonly string[] RawTexts = ["", " Cafe\u0301", " one\r\ntwo", " one\n\rtwo\u2028three", " a\u000Bb\u000Cc\u0085d\u2029e", " \u00C5\u212B", " x\uD800y\uDC00\uD83D\uDC4D"];
    private static readonly int[] Parents = [-1, -1, 0, 0, 1, 1, 2, 3, 4, 5, NeverCreated];

    private enum Kind
    {
        Create,
        Title,
        Note,
        Move,
        Archive,
        Restore,
        ArchiveThenRestore,
        ArchiveTree,
        RestoreTree,
        MarkInbox,
        Export,
        UnknownType,
        MissingText,
    }

    private sealed record Draft(Kind Kind, int Item, int Parent, int After, int Device, long Time, int Text);

    private static readonly Gen<(Kind Kind, int Item, int Parent, int After)> What = Gen.Select(
        Gen.OneOf(
            Kind.Title, Kind.Note, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move, Kind.Move,
            Kind.Archive, Kind.Archive, Kind.Restore, Kind.ArchiveThenRestore, Kind.ArchiveThenRestore, Kind.ArchiveTree,
            Kind.RestoreTree, Kind.MarkInbox, Kind.Export, Kind.UnknownType, Kind.MissingText),
        Gen.Int[0, ItemPool - 1],
        Gen.OneOf(Parents),
        Gen.OneOf(Afters));

    private static readonly Gen<(int Device, long Time, int Text)> When = Gen.Select(
        Gen.Int[0, Devices.Count - 1],
        Gen.OneOf(Times),
        Gen.Int[0, 3]);

    private static readonly Gen<Draft> DraftGen = Gen.Select(What, When,
        (what, when) => new Draft(what.Kind, what.Item, what.Parent, what.After, when.Device, when.Time, when.Text));

    private static Gen<Draft> CreateDraft(int item) => Gen.Select(Gen.OneOf(Parents), Gen.OneOf(Afters), When,
        (parent, after, when) => new Draft(Kind.Create, item, parent, after, when.Device, when.Time, when.Text));

    public static ItemId Item(int index) => new($"b0000000-0000-0000-0000-{index:D12}");

    public static Gen<DomainEvent[]> History { get; } =
        Gen.Select(
            Gen.Int[2, ItemPool],
            Gen.Select(CreateDraft(0), CreateDraft(1), CreateDraft(2), CreateDraft(3), CreateDraft(4), CreateDraft(5),
                (first, second, third, fourth, fifth, sixth) => new[] { first, second, third, fourth, fifth, sixth }),
            Gen.Int[0, ItemPool - 1].SelectMany(CreateDraft).List[0, 2],
            DraftGen.List[0, 14],
            (itemCount, creates, duplicateCreates, others) => Build(creates.Take(itemCount).Concat(duplicateCreates).Concat(others).ToList()));

    public static Gen<(DomainEvent[] Events, DomainEvent[] Shuffled)> HistoryAndShuffle { get; } =
        History.SelectMany(history => Gen.Shuffle(history), (history, shuffled) => (history, shuffled));

    private static DomainEvent[] Build(List<Draft> drafts)
    {
        var result = new List<DomainEvent>();

        EventId EventId() => new($"e0000000-0000-0000-0000-{result.Count * ScrambleStep % ScrambleModulus:D12}");
        ActionId Action() => new($"c0000000-0000-0000-0000-{result.Count:D12}");

        foreach (Draft draft in drafts)
        {
            var device = new DeviceId(Devices[draft.Device]);
            var clock = new EventClock(draft.Time);
            ItemId item = Item(draft.Item);
            var title = new Title($"t{draft.Text}{RawTexts[draft.Text % RawTexts.Length]}");
            var note = new Note($"n{draft.Text}{RawTexts[(draft.Text + 1) % RawTexts.Length]}");
            switch (draft.Kind)
            {
                case Kind.Create:
                    result.Add(new ItemCreated(EventId(), device, clock, Action(), item, Ref(draft.Parent), Ref(draft.After),
                        draft.Text == TextWithoutTitleOrNote ? null : title, draft.Text == TextWithoutTitleOrNote ? null : note));
                    break;
                case Kind.Title:
                    result.Add(new ItemTitleChanged(EventId(), device, clock, Action(), item, title));
                    break;
                case Kind.Note:
                    result.Add(new ItemNoteChanged(EventId(), device, clock, Action(), item, note));
                    break;
                case Kind.Move:
                    result.Add(new ItemMoved(EventId(), device, clock, Action(), item, Ref(draft.Parent), Ref(draft.After)));
                    break;
                case Kind.Archive:
                    result.Add(new ItemLifecycleChanged(EventId(), device, clock, Action(), item, Lifecycle.Archived));
                    break;
                case Kind.ArchiveTree:
                    result.Add(new TreeLifecycleChanged(EventId(), device, clock, Action(), Lifecycle.Archived));
                    break;
                case Kind.RestoreTree:
                    result.Add(new TreeLifecycleChanged(EventId(), device, clock, Action(), Lifecycle.Live));
                    break;
                case Kind.MarkInbox:
                    result.Add(new TreeInboxSet(EventId(), device, clock, Action(), item));
                    break;
                case Kind.Export:
                    result.Add(new ItemExported(EventId(), device, clock, Action(), item, ExportFormat.Markdown, Projector.Empty.AddRange(result).Seen()));
                    break;
                case Kind.UnknownType:
                    result.Add(new FutureEvent(EventId(), device, clock, Action()));
                    break;
                case Kind.MissingText when MissesTitle(draft.Text):
                    result.Add(new ItemTitleChanged(EventId(), device, clock, Action(), item, null));
                    break;
                case Kind.MissingText:
                    result.Add(new ItemNoteChanged(EventId(), device, clock, Action(), item, null));
                    break;
                case Kind.Restore:
                    result.Add(new ItemLifecycleChanged(EventId(), device, clock, Action(), item, Lifecycle.Live));
                    break;
                case Kind.ArchiveThenRestore:
                    result.Add(new ItemLifecycleChanged(EventId(), device, clock, Action(), item, Lifecycle.Archived));
                    result.Add(new ItemLifecycleChanged(EventId(), device, new EventClock(clock.Value + 1), Action(), item, Lifecycle.Live));
                    break;
            }
        }

        return [.. result];
    }

    private static ItemId? Ref(int index) => index < 0 ? null : Item(index);

    private static bool MissesTitle(int text) => text % 2 == 0;
}
