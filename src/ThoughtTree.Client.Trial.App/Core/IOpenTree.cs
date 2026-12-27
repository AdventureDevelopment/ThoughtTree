using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Core;

public interface IOpenTree
{
    public event Action<TreeChanged>? Changed;

    public Tree Tree { get; }

    public Task Add(IReadOnlyList<TreeEvent> events);

    public IEnumerable<Stamp> Stamps();

    public ItemId NewItemId();
}
