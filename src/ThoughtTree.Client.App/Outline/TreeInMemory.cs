using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public sealed class TreeInMemory : ITreeReading, ITreeWriting
{
    private readonly TimeProvider time;
    private readonly IIdGenerator ids;
    private readonly DeviceId device;
    private Projector projector = Projector.Empty;

    public TreeInMemory(TimeProvider time, IIdGenerator ids)
    {
        this.time = time;
        this.ids = ids;
        this.device = new DeviceId(this.NextId());
    }

    internal event Action<WrittenEvents>? Written;

    internal Tree Tree => this.projector.Tree;

    internal EventClock? LatestClock => this.projector.HighestClock;

    Projector ITreeReading.Projector => this.projector;

    DeviceId ITreeReading.Device => this.device;

    internal ItemId NewItemId() => new(this.NextId());

    internal void Create(ItemId item, Place place, Title title, Note note) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Create(stamp, item, place, title, note));

    internal void CreateInbox(Title title)
    {
        var inbox = this.NewItemId();
        var action = this.NewAction();
        this.Write(action, stamp => OutlineCommands.Create(stamp, inbox, OutlineCommands.EndOf(this.Tree, null), title));
        this.Write(action, stamp => OutlineCommands.MarkInbox(stamp, inbox));
    }

    internal void CreateAll(Tutorial tutorial)
    {
        var places = new PlacesByDepth(new Place(null, null));
        foreach (var tutorialItem in tutorial.Items)
        {
            var item = this.NewItemId();
            this.Create(item, places.Next(item, tutorialItem.Depth), new Title(tutorialItem.Title), new Note(tutorialItem.Note));
        }
    }

    internal void Rename(ItemId item, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Rename(stamp, item, title));

    internal void ChangeNote(ItemId item, Note note) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.ChangeNote(stamp, item, note));

    internal void ChangeNoteAndCreate(ItemId item, Note note, IReadOnlyList<PlacedItem> created)
    {
        var action = this.NewAction();
        this.Write(action, stamp => OutlineCommands.ChangeNote(stamp, item, note));
        foreach (var placed in created)
        {
            this.Write(action, stamp => OutlineCommands.Create(stamp, placed.Item, placed.Place, placed.Title, placed.Note));
        }
    }

    internal ItemMoved Move(ItemId item, Place place) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Move(stamp, item, place));

    internal void MoveBack(IEnumerable<MadeMove> moves)
    {
        var action = this.NewAction();
        foreach (var made in moves.Reverse())
        {
            this.Write(action, stamp => OutlineCommands.MoveBack(stamp, made.Move, made.Before));
        }
    }

    internal PreparedBranch Prepare(Place place)
    {
        var action = this.NewAction();
        return new PreparedBranch(this.projector, place, this.NewItemId, highest => this.StampAfter(highest, action));
    }

    internal AddOutcome Adopt(PreparedBranch branch)
    {
        if (!ReferenceEquals(branch.MadeFrom, this.projector))
        {
            return AddOutcome.TreeChanged;
        }

        this.projector = branch.WithBranch;
        if (!branch.Created.IsNone())
        {
            this.Written?.Invoke(WrittenEvents.Created(branch.Created));
        }

        return AddOutcome.Added;
    }

    void ITreeWriting.Write(Func<Stamp, TreeEvent> command) => this.Write(this.NewAction(), command);

    private TEvent Write<TEvent>(ActionId action, Func<Stamp, TEvent> command)
        where TEvent : TreeEvent
    {
        var stamp = this.StampAfter(this.projector.HighestClock, action);
        var treeEvent = command(stamp);
        if (treeEvent.EventId != stamp.EventId || treeEvent.Clock != stamp.Clock)
        {
            throw new ArgumentException("The event does not carry the stamp it was given.", nameof(command));
        }

        this.projector = this.projector.Add(treeEvent);
        this.Written?.Invoke(WrittenEvents.One(treeEvent));
        return treeEvent;
    }

    private Stamp StampAfter(EventClock? highest, ActionId action) =>
        Stamp.Next(this.device, this.time.GetUtcNow(), highest, new EventId(this.NextId()), action);

    private ActionId NewAction() => new(this.NextId());

    private string NextId() => this.ids.NewId().ToString();
}
