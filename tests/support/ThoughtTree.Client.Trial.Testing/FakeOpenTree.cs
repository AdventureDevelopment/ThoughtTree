using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.Testing;

public sealed class FakeOpenTree : IOpenTree
{
    private static readonly DeviceId OwnDevice = new("own");

    private static readonly DeviceId OtherDevice = new("other");

    private static readonly DateTimeOffset Now = new(2026, 1, 5, 9, 0, 0, TimeSpan.Zero);

    private readonly List<TreeEvent> written = [];

    private Projector projector = Projector.Empty;

    private int issued;

    public event Action<TreeChanged>? Changed;

    public Tree Tree => this.projector.Tree;

    public IReadOnlyList<TreeEvent> Written => this.written;

    public TaskCompletionSource? Storing { get; set; }

    public static FakeOpenTree With(string indentedTitles)
    {
        var openTree = new FakeOpenTree();
        var parents = new Stack<ItemId>();
        foreach (var line in indentedTitles.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var level = (line.Length - line.TrimStart().Length) / 2;
            while (parents.Count > level)
            {
                parents.Pop();
            }

            parents.Push(openTree.Arrive(line.Trim(), parents.Count > 0 ? parents.Peek() : null));
        }

        return openTree;
    }

    public Task Add(IReadOnlyList<TreeEvent> events)
    {
        this.written.AddRange(events);
        this.Take(events, ChangeOrigin.Own);
        return this.Storing?.Task ?? Task.CompletedTask;
    }

    public IEnumerable<Stamp> Stamps() => this.StampsOf(OwnDevice);

    public ItemId NewItemId() => new($"item-{++this.issued}");

    public ItemId Arrive(string title, ItemId? parent)
    {
        var item = this.NewItemId();
        this.Arrive(OutlineCommands.Create(this.StampOfTheOther(), item, OutlineCommands.EndOf(this.Tree, parent), new Title(title)));
        return item;
    }

    public void ArriveOnTop(string title) =>
        this.Arrive(OutlineCommands.Create(this.StampOfTheOther(), this.NewItemId(), new Place(null, null), new Title(title)));

    public void ArriveRenamed(string title, string newTitle) =>
        this.Arrive(OutlineCommands.Rename(this.StampOfTheOther(), this.ItemOf(title), new Title(newTitle)));

    public void ArriveMovedToTheTop(string title) =>
        this.Arrive(OutlineCommands.Move(this.StampOfTheOther(), this.ItemOf(title), new Place(null, null)));

    public void ArriveArchived(string title)
    {
        var stamp = this.StampOfTheOther();
        this.Arrive(new ItemLifecycleChanged(stamp.EventId, stamp.Device, stamp.Clock, stamp.Action, this.ItemOf(title), Lifecycle.Archived));
    }

    public ItemId ItemOf(string title) => this.Tree.AllItems.Single(item => item.Title.Text == title).Id;

    private void Arrive(TreeEvent treeEvent) => this.Take([treeEvent], ChangeOrigin.Arrived);

    private void Take(IReadOnlyList<TreeEvent> events, ChangeOrigin origin)
    {
        this.projector = this.projector.AddRange(events);
        this.Changed?.Invoke(new TreeChanged(events, this.Tree, origin));
    }

    private Stamp StampOfTheOther() => this.StampsOf(OtherDevice).First();

    private IEnumerable<Stamp> StampsOf(DeviceId device)
    {
        var highest = this.projector.HighestClock;
        while (true)
        {
            var number = ++this.issued;
            var stamp = Stamp.Next(device, Now, highest, new EventId($"event-{number}"), new ActionId($"action-{number}"));
            highest = stamp.Clock;
            yield return stamp;
        }
    }
}
