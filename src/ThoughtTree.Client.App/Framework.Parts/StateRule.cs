using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

internal sealed record StateRule<TState>(TState Empty, Func<TState, DomainEvent, TState> After)
    where TState : class;
