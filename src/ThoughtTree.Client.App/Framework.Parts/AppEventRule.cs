using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Client.App.Framework.Parts;

internal sealed record AppEventRule<TState>(TState Empty, Func<TState, IAppEvent, TState> After)
    where TState : class;
