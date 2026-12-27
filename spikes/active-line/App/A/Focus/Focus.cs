using Fluxor;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A.Focus;

public sealed record FocusOpened(ItemId Item) : IEvent;

public sealed record FocusLeft : IEvent;

public sealed record RenameHeading;

/// What Focus needs: somebody who writes its title, and whether that is going on.
public interface IHeadingField
{
    bool IsOpen { get; }

    void Rename(Item item);
}

public sealed record FocusState(ItemId? Item);

public sealed class FocusFeature : Feature<FocusState>
{
    public override string GetName() => "focus";

    protected override FocusState GetInitialState() => new((ItemId?)null);
}

public static class FocusReducers
{
    [ReducerMethod]
    public static FocusState On(FocusState state, FocusOpened opened) => new(opened.Item);

    [ReducerMethod(typeof(FocusLeft))]
    public static FocusState OnLeft(FocusState state) => new((ItemId?)null);
}

public sealed class FocusEffects(FocusDisplay display, TreeStore tree, IHeadingField field)
{
    private readonly FocusDisplay display = display;
    private readonly TreeStore tree = tree;
    private readonly IHeadingField field = field;

    [EffectMethod(typeof(RenameHeading))]
    public Task Handle(IDispatcher dispatcher)
    {
        this.field.Rename(this.tree.Tree.Find(this.display.Item!.Value)!);
        return Task.CompletedTask;
    }
}

/// The focused item is gone when the tree no longer shows it, but not while its title is written.
public sealed class FocusDisplay(IState<FocusState> focus, IHeadingField field, TreeStore tree) : IHome
{
    private readonly IState<FocusState> focus = focus;
    private readonly IHeadingField field = field;
    private readonly TreeStore tree = tree;

    public ItemId? Item => this.focus.Value.Item is { } item && (this.tree.Tree.Shows(item) || this.field.IsOpen) ? item : null;

    public string? Heading => this.Item is { } item ? this.tree.Tree.Find(item)?.Title : null;
}
