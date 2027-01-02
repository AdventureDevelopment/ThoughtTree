using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IFeatureStates
{
    public void Keep<TState>(TState empty, Func<TState, DomainEvent, TState> after)
        where TState : class;

    public void Keep<TState>(TState empty, Func<TState, IAppEvent, TState> after)
        where TState : class;
}
