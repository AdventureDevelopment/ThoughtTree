using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>Writes the events the Domain commands build and projects them, in memory only (ADR-002, ADR-027).</summary>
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

    public ItemId NewItemId() => new(this.NextId());

    public void Create(ItemId item, Place place, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Create(stamp, item, place, title));

    public void CreateAll(TutorialTree tutorial) => this.CreateUnder(null, tutorial.Lessons);

    public void Rename(ItemId item, Title title) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Rename(stamp, item, title));

    public ItemMoved Move(ItemId item, Place place) =>
        this.Write(this.NewAction(), stamp => OutlineCommands.Move(stamp, item, place));

    /// <summary>Reverts the moves, newest first, as one action (ADR-059, ADR-067).</summary>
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
