using Fluxor;

namespace ThoughtTree.Client.App.General;

internal abstract class Listener<THeard> : Effect<THeard>
{
    private readonly ListenerErrors errors;

    protected Listener(ListenerErrors errors) => this.errors = errors;

    public sealed override Task HandleAsync(THeard action, IDispatcher dispatcher)
    {
        try
        {
            this.Hear(action, dispatcher);
        }
        catch (Exception error)
        {
            this.errors.Tell(error);
        }

        return Task.CompletedTask;
    }

    protected abstract void Hear(THeard heard, IDispatcher appStore);
}
