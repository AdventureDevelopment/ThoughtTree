namespace ThoughtTree.Domain.Outline;

public abstract record EventLogChange
{
    private protected EventLogChange(IReadOnlyCollection<TreeEvent> inAgreedOrder)
    {
        this.InAgreedOrder = inAgreedOrder;
    }

    private protected IReadOnlyCollection<TreeEvent> InAgreedOrder { get; }

    public abstract TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply);

    public sealed override string ToString() => $"{this.GetType().Name} with {this.InAgreedOrder.Count} events";
}

internal sealed record AddedAtTheEnd(IReadOnlyCollection<TreeEvent> InAgreedOrder) : EventLogChange(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(soFar, apply);
}

internal sealed record FromTheStart(IReadOnlyCollection<TreeEvent> InAgreedOrder) : EventLogChange(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, TreeEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(empty, apply);
}
