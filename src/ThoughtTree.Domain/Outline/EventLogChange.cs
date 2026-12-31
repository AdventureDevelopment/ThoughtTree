namespace ThoughtTree.Domain.Outline;

public abstract record EventLogChange
{
    private protected EventLogChange(IReadOnlyCollection<DomainEvent> inAgreedOrder)
    {
        this.InAgreedOrder = inAgreedOrder;
    }

    private protected IReadOnlyCollection<DomainEvent> InAgreedOrder { get; }

    public abstract TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, DomainEvent, TResult> apply);

    public sealed override string ToString() => $"{this.GetType().Name} with {this.InAgreedOrder.Count} events";
}

internal sealed record AddedAtTheEnd(IReadOnlyCollection<DomainEvent> InAgreedOrder) : EventLogChange(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, DomainEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(soFar, apply);
}

internal sealed record FromTheStart(IReadOnlyCollection<DomainEvent> InAgreedOrder) : EventLogChange(InAgreedOrder)
{
    public override TResult Replay<TResult>(TResult soFar, TResult empty, Func<TResult, DomainEvent, TResult> apply) =>
        this.InAgreedOrder.Aggregate(empty, apply);
}
