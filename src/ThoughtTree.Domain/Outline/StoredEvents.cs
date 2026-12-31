namespace ThoughtTree.Domain.Outline;

public abstract record StoredEvents
{
    private protected StoredEvents(IReadOnlyCollection<TreeEvent> inAgreedOrder)
    {
        this.InAgreedOrder = inAgreedOrder;
    }

    private protected IReadOnlyCollection<TreeEvent> InAgreedOrder { get; }

    public abstract TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply);

    public sealed override string ToString() => $"{this.GetType().Name} with {this.InAgreedOrder.Count} events";
}

internal sealed record AddedAtTheEnd(IReadOnlyCollection<TreeEvent> InAgreedOrder) : StoredEvents(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(soFar, apply);
}

internal sealed record FromTheStart(IReadOnlyCollection<TreeEvent> InAgreedOrder) : StoredEvents(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(empty, apply);
}
