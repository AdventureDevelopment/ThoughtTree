using Fluxor.Blazor.Web.Components;
using LineSpike.App.General;

namespace LineSpike.Shell.General;

/// Asks after every event whether it shows something else now.
public abstract class Smart<TShown> : FluxorComponent
{
    protected TShown Shown { get; private set; } = default!;

    protected abstract TShown Now { get; }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        this.Shown = this.Now;
        this.Changed(this.Shown);
        this.SubscribeToAction<IEvent>(_ => this.Ask());
    }

    protected virtual bool Same(TShown before, TShown now) => EqualityComparer<TShown>.Default.Equals(before, now);

    protected virtual void Changed(TShown now)
    {
    }

    private void Ask()
    {
        var now = this.Now;
        if (!this.Same(this.Shown, now))
        {
            this.Shown = now;
            this.Changed(now);
            this.StateHasChanged();
        }
    }
}

public abstract class SmartList : Smart<IReadOnlyList<Row>?>
{
    protected RowKeys Keys { get; } = new();

    protected override void Changed(IReadOnlyList<Row>? now) => this.Keys.Shown(now);

    protected override bool Same(IReadOnlyList<Row>? before, IReadOnlyList<Row>? now) =>
        before is null || now is null ? before is null && now is null : before.SequenceEqual(now);
}
