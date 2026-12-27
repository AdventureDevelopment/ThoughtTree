using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

public sealed class TreeListener(IOpenTree openTree)
{
    private readonly IOpenTree openTree = openTree;

    [EffectMethod(typeof(StoreInitializedAction))]
    public Task Start(IDispatcher dispatcher)
    {
        this.openTree.Changed += dispatcher.Dispatch;
        return Task.CompletedTask;
    }
}
