using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>Writes the events of the user's actions and projects them, in memory only (ADR-002).</summary>
internal sealed class TreeInMemory(TimeProvider time, IIdGenerator ids)
{
    private readonly DeviceId device = new(ids.NewId().ToString());
    private Projector projector = Projector.Empty;
    private EventClock? highestClock;

    public Tree Tree => this.projector.Tree;

    public ItemId Create(Place place, Title title)
    {
        var item = new ItemId(ids.NewId().ToString());
        this.Write((eventId, clock, action) => new ItemCreated(eventId, this.device, clock, action, item, place.Parent, place.After, title));
        return item;
    }

    public void Rename(ItemId item, Title title) =>
        this.Write((eventId, clock, action) => new ItemTitleChanged(eventId, this.device, clock, action, item, title));

    public void Move(ItemId item, Place place) =>
        this.Write((eventId, clock, action) => new ItemMoved(eventId, this.device, clock, action, item, place.Parent, place.After));

    private void Write(Func<EventId, EventClock, ActionId, TreeEvent> makeEvent)
    {
        var clock = HybridClock.Next(time.GetUtcNow(), this.highestClock);
        this.highestClock = clock;
        var treeEvent = makeEvent(new EventId(ids.NewId().ToString()), clock, new ActionId(ids.NewId().ToString()));
        this.projector = this.projector.Add(treeEvent);
    }
}
