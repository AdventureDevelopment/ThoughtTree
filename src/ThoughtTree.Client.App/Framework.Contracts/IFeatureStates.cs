using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Contracts;

public interface IFeatureStates
{
    public void Keep<TState>(TState empty, Func<TState, TreeEvent, TState> after)
        where TState : class;
}
