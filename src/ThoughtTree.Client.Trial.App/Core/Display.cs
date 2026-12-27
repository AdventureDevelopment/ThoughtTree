using Fluxor;

namespace ThoughtTree.Client.Trial.App.Core;

public abstract class Display<TShown> : IStateChangedNotifier
    where TShown : class
{
    private TShown? shown;

    public event EventHandler? StateChanged;

    public TShown Shown => this.shown ??= this.WorkOut();

    [EffectMethod]
    public Task On(UserEvent userEvent, IDispatcher dispatcher) => this.Refresh();

    [EffectMethod]
    public Task On(AppEvent appEvent, IDispatcher dispatcher) => this.Refresh();

    protected abstract TShown WorkOut();

    private Task Refresh()
    {
        var before = this.shown;
        this.shown = this.WorkOut();
        if (!this.shown.Equals(before))
        {
            this.StateChanged?.Invoke(this, EventArgs.Empty);
        }

        return Task.CompletedTask;
    }
}
