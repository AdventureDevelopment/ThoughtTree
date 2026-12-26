using System.Collections.Immutable;
using AppStore.Shared.Events;

namespace AppStore.Own.Store;

public sealed record SliceKey<TState>(string Name);

public interface ISlice
{
    string Name { get; }

    object Start { get; }

    object Take(object state, IEvent happened);
}

public abstract class Slice<TState>(SliceKey<TState> key, TState start) : ISlice
    where TState : class
{
    public string Name { get; } = key.Name;

    public object Start { get; } = start;

    public object Take(object state, IEvent happened) => this.Take((TState)state, happened);

    protected abstract TState Take(TState state, IEvent happened);
}

public sealed record States(ImmutableDictionary<string, object> ByName)
{
    public TState Of<TState>(SliceKey<TState> key) => (TState)this.ByName[key.Name];
}

public sealed record Report(IEvent Happened, States Before, States After);

public sealed class Store
{
    private readonly IReadOnlyList<ISlice> slices;
    private readonly Queue<IEvent> waiting = new();
    private bool handingOver;

    public Store(IReadOnlyList<ISlice> slices)
    {
        this.slices = slices;
        this.States = new States(slices.ToImmutableDictionary(slice => slice.Name, slice => slice.Start));
    }

    public event Action<Report>? Reported;

    public States States { get; private set; }

    public void Take(IEvent happened)
    {
        this.waiting.Enqueue(happened);
        if (this.handingOver)
        {
            return;
        }

        this.handingOver = true;
        try
        {
            while (this.waiting.TryDequeue(out var next))
            {
                this.HandOver(next);
            }
        }
        finally
        {
            this.handingOver = false;
        }
    }

    private void HandOver(IEvent happened)
    {
        var before = this.States;
        var after = before.ByName;
        foreach (var slice in this.slices)
        {
            after = after.SetItem(slice.Name, slice.Take(before.ByName[slice.Name], happened));
        }

        this.States = ReferenceEquals(after, before.ByName) ? before : new States(after);
        this.Reported?.Invoke(new Report(happened, before, this.States));
    }
}
