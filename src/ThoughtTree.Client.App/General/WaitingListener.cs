using Fluxor;

namespace ThoughtTree.Client.App.General;

internal abstract class WaitingListener<THeard> : Effect<THeard>
{
    private readonly ListenerErrors errors;

    protected WaitingListener(ListenerErrors errors) => this.errors = errors;

    public sealed override async Task HandleAsync(THeard action, IDispatcher dispatcher)
    {
        try
        {
            await this.HearAsync(action, dispatcher);
        }
        catch (Exception error)
        {
            this.errors.Tell(error);
        }
    }

    protected abstract Task HearAsync(THeard heard, IDispatcher appStore);
}
