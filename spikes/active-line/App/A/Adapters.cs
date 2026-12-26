using Fluxor;
using LineSpike.App.A.Capture;
using LineSpike.App.A.Focus;
using LineSpike.App.A.Lines;
using LineSpike.App.A.Outline;
using LineSpike.App.General;
using LineSpike.Domain;

namespace LineSpike.App.A;

public sealed class OutlineOwnsLines(IEnumerable<IHome> home) : ILineOwner
{
    public static readonly OwnerName Owner = new("outline");

    private readonly IEnumerable<IHome> home = home;

    public OwnerName Name => Owner;

    public LineRules Rules => new(EnterMeans.NextLine, EscapeMeans.Forget, Moving.Free, this.home.SingleOrDefault()?.Item);

    public IEvent? Began(ItemId item) => null;

    public IEvent? Ended() => null;
}

public sealed class CaptureOwnsLines : ILineOwner
{
    public static readonly OwnerName Owner = new("capture");

    public OwnerName Name => Owner;

    public LineRules Rules => new(EnterMeans.NextLine, EscapeMeans.Keep, Moving.Free, CaptureDisplay.Inbox);

    public IEvent? Began(ItemId item) => new CaptureLineBegan(item);

    public IEvent? Ended() => new CaptureLineEnded();
}

public sealed class FocusOwnsLines : ILineOwner
{
    public static readonly OwnerName Owner = new("focus");

    public OwnerName Name => Owner;

    public LineRules Rules => new(EnterMeans.End, EscapeMeans.Forget, Moving.Fixed, null);

    public IEvent? Began(ItemId item) => null;

    public IEvent? Ended() => null;
}

public sealed class LineInOutline(IState<LinesState> lines, IDispatcher dispatcher, TreeStore tree, INames names, OutlineOwnsLines owner) : IOutlineGap
{
    private readonly IState<LinesState> lines = lines;
    private readonly IDispatcher dispatcher = dispatcher;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly OutlineOwnsLines owner = owner;

    public Gap? Gap => this.lines.Value.Of(this.owner.Name)?.Gap(this.tree.Tree);

    public void Rename(Item item) => this.dispatcher.Dispatch(new OpenLine(new OpenedLine(this.owner.Name, Line.Renaming(item, this.owner.Rules)), Opening.Instead));

    public void New(Position at) => this.dispatcher.Dispatch(new OpenLine(new OpenedLine(this.owner.Name, Line.NewAt(this.names.Next(), at, this.owner.Rules)), Opening.Instead));
}

public sealed class LineInCapture(IState<LinesState> lines, IDispatcher dispatcher, TreeStore tree, INames names, CaptureOwnsLines owner) : ICaptureGap
{
    private readonly IState<LinesState> lines = lines;
    private readonly IDispatcher dispatcher = dispatcher;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private readonly CaptureOwnsLines owner = owner;

    public Gap? Gap => this.lines.Value.Of(this.owner.Name)?.Gap(this.tree.Tree);

    public void New(Position at) => this.dispatcher.Dispatch(new OpenLine(new OpenedLine(this.owner.Name, Line.NewAt(this.names.Next(), at, this.owner.Rules)), Opening.Over));
}

public sealed class LineInHeading(IState<LinesState> lines, IDispatcher dispatcher, FocusOwnsLines owner) : IHeadingField
{
    private readonly IState<LinesState> lines = lines;
    private readonly IDispatcher dispatcher = dispatcher;
    private readonly FocusOwnsLines owner = owner;

    public bool IsOpen => this.lines.Value.Of(this.owner.Name) is not null;

    public void Rename(Item item) => this.dispatcher.Dispatch(new OpenLine(new OpenedLine(this.owner.Name, Line.Renaming(item, this.owner.Rules)), Opening.Instead));
}
