using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TreeInMemory
{
    private readonly TimeProvider time;
    private readonly IIdGenerator ids;
    private readonly IHandOutStoredEvents features;
    private readonly DeviceId device;
    private Projector projector = Projector.Empty;

    public TreeInMemory(TimeProvider time, IIdGenerator ids, IHandOutStoredEvents features)
    {
        this.time = time;
        this.ids = ids;
        this.features = features;
        this.device = new DeviceId(this.NextId());
    }

    public event Action<WrittenEvents>? Written;

    public Tree Tree => this.projector.Tree;

    public EventClock? LatestClock => this.projector.HighestClock;

    public ItemId NewItemId() => new(this.NextId());

    public void Create(ItemId item, Place place, Title title, Note note) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Create(stamp, item, place, title, note));

    public void CreateInbox(Title title)
    {
        var inbox = this.NewItemId();
        var action = this.NewAction();
        this.Write(action, stamp => OutlineCommands.Create(stamp, inbox, OutlineCommands.EndOf(this.Tree, null), title));
        this.Write(action, stamp => OutlineCommands.MarkInbox(stamp, inbox));
    }

    public void CreateAll(Tutorial tutorial)
    {
        var places = new PlacesByDepth(new Place(null, null));
        foreach (var tutorialItem in tutorial.Items)
        {
            var item = this.NewItemId();
            this.Create(item, places.Next(item, tutorialItem.Depth), new Title(tutorialItem.Title), new Note(tutorialItem.Note));
        }
    }

    public void Rename(ItemId item, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Rename(stamp, item, title));

    public void ChangeNote(ItemId item, Note note) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.ChangeNote(stamp, item, note));

    public void ChangeNoteAndCreate(ItemId item, Note note, IReadOnlyList<PlacedItem> created)
    {
        var action = this.NewAction();
        this.Write(action, stamp => OutlineCommands.ChangeNote(stamp, item, note));
        foreach (var placed in created)
        {
            this.Write(action, stamp => OutlineCommands.Create(stamp, placed.Item, placed.Place, placed.Title, placed.Note));
        }
    }

    public ItemMoved Move(ItemId item, Place place) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Move(stamp, item, place));

    public void MoveBack(IEnumerable<MadeMove> moves)
    {
        var action = this.NewAction();
        foreach (var made in moves.Reverse())
        {
            this.Write(action, stamp => OutlineCommands.MoveBack(stamp, made.Move, made.Before));
        }
    }

    public ExportPoint Seen() => this.projector.Seen();

    public ItemExported? LatestExportOf(ItemId item) => this.projector.LatestExportOf(item);

    public bool HasExported() => this.projector.HasExportFrom(this.device);

    public void Export(ItemId item, ExportFormat format, ExportPoint seen) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Export(stamp, item, format, seen));

    public PreparedBranch Prepare(Place place)
    {
        var action = this.NewAction();
        return new PreparedBranch(this.projector, place, this.NewItemId, highest => this.StampAfter(highest, action));
    }

    public AddOutcome Adopt(PreparedBranch branch)
    {
        if (!ReferenceEquals(branch.MadeFrom, this.projector))
        {
            return AddOutcome.TreeChanged;
        }

        this.Keep(branch.WithBranch);
        if (!branch.Created.IsNone())
        {
            this.Written?.Invoke(WrittenEvents.Created(branch.Created));
        }

        return AddOutcome.Added;
    }

    private TEvent Write<TEvent>(ActionId action, Func<Stamp, TEvent> command)
        where TEvent : TreeEvent
    {
        var treeEvent = command(this.StampAfter(this.projector.HighestClock, action));
        this.Keep(this.projector.Add(treeEvent));
        this.Written?.Invoke(WrittenEvents.One(treeEvent));
        return treeEvent;
    }

    private void Keep(Projector next)
    {
        var before = this.projector;
        this.projector = next;
        this.features.HandOut(next.StoredSince(before));
    }

    private Stamp StampAfter(EventClock? highest, ActionId action) =>
        Stamp.Next(this.device, this.time.GetUtcNow(), highest, new EventId(this.NextId()), action);

    private ActionId NewAction() => new(this.NextId());

    private string NextId() => this.ids.NewId().ToString();
}
