using Fluxor;

namespace ThoughtTree.Client.App.General;

internal abstract class Listener<THeard> : WaitingListener<THeard>
{
    protected Listener(ListenerErrors errors)
        : base(errors)
    {
    }

    protected sealed override Task HearAsync(THeard heard, IDispatcher appStore)
    {
        this.Hear(heard, appStore);
        return Task.CompletedTask;
    }

    protected abstract void Hear(THeard heard, IDispatcher appStore);
}
