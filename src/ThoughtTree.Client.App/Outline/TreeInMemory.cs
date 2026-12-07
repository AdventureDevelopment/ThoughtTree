using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TreeInMemory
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

    public Tree Tree => this.projector.Tree;

    public EventClock? LatestClock => this.projector.HighestClock;

    public ItemId NewItemId() => new(this.NextId());

    public void Create(ItemId item, Place place, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Create(stamp, item, place, title));

    public void CreateAll(TutorialTree tutorial) => this.CreateUnder(null, tutorial.TopLevelItems);

    public void Rename(ItemId item, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Rename(stamp, item, title));

    public void ChangeNote(ItemId item, Note note) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.ChangeNote(stamp, item, note));

    public void ChangeNoteAndAddInside(ItemId item, Note note, IReadOnlyList<NewThought> thoughts)
    {
        var action = this.NewAction();
        this.Write(action, stamp => OutlineCommands.ChangeNote(stamp, item, note));
        var parents = new List<ItemId> { item };
        var lastChildren = new List<ItemId?> { null };
        foreach (var thought in thoughts)
        {
            var created = this.NewItemId();
            var place = new Place(parents[thought.Depth], lastChildren[thought.Depth]);
            this.Write(action, stamp => OutlineCommands.Create(stamp, created, place, thought.Title.ToTitle(), thought.Note.ToNote()));
            lastChildren[thought.Depth] = created;
            parents.RemoveRange(thought.Depth + 1, parents.Count - thought.Depth - 1);
            lastChildren.RemoveRange(thought.Depth + 1, lastChildren.Count - thought.Depth - 1);
            parents.Add(created);
            lastChildren.Add(null);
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

    private void CreateUnder(ItemId? parent, IReadOnlyList<TutorialItem> items)
    {
        ItemId? above = null;
        foreach (var tutorialItem in items)
        {
            var item = this.NewItemId();
            this.Create(item, new Place(parent, above), tutorialItem.Title.ToTitle());
            this.CreateUnder(item, tutorialItem.Children);
            above = item;
        }
    }

    private TEvent Write<TEvent>(ActionId action, Func<Stamp, TEvent> command)
        where TEvent : TreeEvent
    {
        var stamp = Stamp.Next(this.device, this.time.GetUtcNow(), this.projector.HighestClock, new EventId(this.NextId()), action);
        var treeEvent = command(stamp);
        this.projector = this.projector.Add(treeEvent);
        return treeEvent;
    }

    private ActionId NewAction() => new(this.NextId());

    private string NextId() => this.ids.NewId().ToString();
}
