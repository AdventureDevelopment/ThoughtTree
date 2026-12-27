using Fluxor;
using LineSpike.App.B.Lines;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.B.Outline;

public sealed record RenameHere(ItemId Item);

public sealed record NewLineBelow(ItemId Item);

public sealed class OutlineEffects(TreeStore tree, INames names, IEnumerable<IHome> home)
{
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly IEnumerable<IHome> home = home;

    private LineRules Rules => new(EnterMeans.NextLine, EscapeMeans.Forget, Moving.Free, this.home.SingleOrDefault()?.Item);

    [EffectMethod]
    public Task Handle(RenameHere command, IDispatcher dispatcher) =>
        Open(Line.Renaming(this.tree.Tree.Find(command.Item)!, this.Rules), dispatcher);

    [EffectMethod]
    public Task Handle(NewLineBelow command, IDispatcher dispatcher) =>
        Open(Line.NewAt(this.names.Next(), new Position(this.tree.Tree.Find(command.Item)!.Parent, command.Item), this.Rules), dispatcher);

    private static Task Open(Line line, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new OpenLine(new OpenedLine(OutlineDisplay.Opener, line), Opening.Instead));
        return Task.CompletedTask;
    }
}

public sealed class OutlineDisplay(TreeStore tree, IState<LinesState> lines, IEnumerable<IHome> home)
{
    public static readonly Opener Opener = new("outline");

    private readonly TreeStore tree = tree;
    private readonly IState<LinesState> lines = lines;
    private readonly IEnumerable<IHome> home = home;

    public IReadOnlyList<Row> Rows =>
        General.Rows.Of(this.tree, this.home.SingleOrDefault()?.Item, this.lines.Value.Of(Opener)?.Gap(this.tree.Tree));
}
