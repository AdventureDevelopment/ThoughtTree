using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Outline;

public sealed record FoldTapped(RowKey Row) : IEvent;

public sealed record AddHere(Target Target);

public sealed record LineOpened(NewLine Line) : IEvent;

/// Where a new line stands. What is written in it, the interaction knows.
public sealed record NewLine(ItemId Item, Position At);

public sealed record OutlineState(ImmutableHashSet<ItemId> Collapsed, NewLine? Line);

public sealed class OutlineFeature : Feature<OutlineState>
{
    public override string GetName() => "outline";

    protected override OutlineState GetInitialState() => new([], null);
}

public static class OutlineReducers
{
    [ReducerMethod]
    public static OutlineState On(OutlineState state, FoldTapped tapped) =>
        state with { Collapsed = state.Collapsed.Contains(tapped.Row.Item) ? state.Collapsed.Remove(tapped.Row.Item) : state.Collapsed.Add(tapped.Row.Item) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, LineOpened opened) => state with { Line = opened.Line };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, TitleKept kept) => state.Line?.Item == kept.Row.Item ? state with { Line = null } : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static OutlineState OnDropped(OutlineState state) => state.Line is null ? state : state with { Line = null };
}

public sealed class AddHereOffer : ICommandOffer
{
    public string Name => "add-here";

    public string Text => "Add here";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Count <= 1;

    public object For(Target target) => new AddHere(target);
}

/// For the outline a written title is a new item where its line stands, or a new name.
public sealed class OutlineEffects(IState<OutlineState> outline, OutlineDisplay display, TreeStore tree, INames names)
{
    private readonly IState<OutlineState> outline = outline;
    private readonly OutlineDisplay display = display;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod]
    public Task Handle(AddHere command, IDispatcher dispatcher)
    {
        var line = new NewLine(new ItemId(this.names.Next()), this.display.Of(command.Target.Pane).NewLineFrom(command.Target.Items));
        dispatcher.Dispatch(new LineOpened(line));
        dispatcher.Dispatch(new TitleOpened(command.Target.Pane, RowKey.Of(line.Item), ""));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public async Task Handle(TitleWritten written, IDispatcher dispatcher)
    {
        var item = written.Row.Item;
        var line = this.outline.Value.Line;
        if (line?.Item == item && string.IsNullOrWhiteSpace(written.Text))
        {
            dispatcher.Dispatch(new WritingEnded());
            return;
        }

        await this.tree.Write(now => (now.Find(item), line) switch
        {
            ({ } existing, _) when existing.Title != written.Text => [new Renamed(this.NextAction(), item, written.Text)],
            (null, { } open) when open.Item == item => [new Created(this.NextAction(), item, written.Text, open.At)],
            _ => [],
        });
        dispatcher.Dispatch(new TitleKept(written.Row));
    }

    private ActionId NextAction() => new(this.names.Next());
}

/// Says which items show, once a change has settled. It compares, so no change needs to be announced to it.
public sealed class ShownRowsEffects(OutlineDisplay display)
{
    private readonly OutlineDisplay display = display;
    private readonly Dictionary<PaneId, IReadOnlyList<OutlineRow>> said = [];

    [EffectMethod]
    public Task On(IEvent happened, IDispatcher dispatcher)
    {
        foreach (var pane in Enum.GetValues<PaneId>())
        {
            var outline = this.display.Of(pane);
            if (!ReferenceEquals(this.said.GetValueOrDefault(pane), outline.Rows))
            {
                this.said[pane] = outline.Rows;
                dispatcher.Dispatch(new RowsShown(pane, outline.ItemsShown()));
            }
        }

        return Task.CompletedTask;
    }
}
