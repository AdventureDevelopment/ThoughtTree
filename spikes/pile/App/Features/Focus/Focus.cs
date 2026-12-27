using Contributions.App.Core.Writing;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Focus;

public sealed record HeadingTapped(PaneId Pane) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

/// A Focus is a page with the rows of one item. Which page shows, the panes know; Focus keeps nothing.
public static class FocusPages
{
    public static (Page Page, ItemId Item)? FocusIn(this IPages? pages, PaneId pane) => pages.TopOf(pane) is { Shows: Page.Rows, About: { } item } page ? (page, item) : null;
}

public sealed class FocusEffects(IEnumerable<IPages> pages, LineKeeper keeper, TreeStore tree)
{
    private static readonly LineRules Rules = new(EnterMeans.End, EscapeMeans.Forget, Moving.Fixed, null, BackspaceAtTheTop.DoesNothing);

    private readonly IPages? pages = pages.SingleOrDefault();
    private readonly LineKeeper keeper = keeper;
    private readonly TreeStore tree = tree;

    [EffectMethod]
    public Task On(HeadingTapped tapped, IDispatcher dispatcher)
    {
        if (this.pages.FocusIn(tapped.Pane) is { } focus && this.tree.Tree.Find(focus.Item) is { } item)
        {
            this.keeper.Open(new OpenedLine(Opener.OfTheTitle(focus.Page), Line.Renaming(item, Rules)), Opening.Instead);
        }

        return Task.CompletedTask;
    }
}

public sealed class FocusOffer : ICommandOffer
{
    public string Name => "focus";

    public string Text => "Focus";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items is [var item] && tree.Shows(item);

    public object For(Target target) => new PageWanted(target.Pane, Page.Rows, target.Items[0]);
}

public sealed record BranchView(ItemId Root) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree)
    {
        var branch = rows.Rows.SkipWhile(row => row.Item != this.Root).ToList();
        var inside = branch.Skip(1).TakeWhile(row => row.Depth > branch[0].Depth).Select(row => row with { Depth = row.Depth - branch[0].Depth - 1 });
        return rows with { Rows = [.. inside], Home = this.Root };
    }
}

public sealed class FocusViews(IEnumerable<IPages> pages) : IViewSource
{
    private readonly IPages? pages = pages.SingleOrDefault();

    public View? For(PaneId pane) => this.pages.FocusIn(pane) is { } focus ? new BranchView(focus.Item) : null;
}

public sealed record FocusHead(OpenedName Name, string Title, Opener Opener, bool IsWritten, string Note);

/// The heading above the branch; asked after an event, when all states have taken it.
public sealed class FocusDisplay(IEnumerable<IPages> pages, IState<LinesState> lines, TreeStore tree)
{
    private readonly IPages? pages = pages.SingleOrDefault();
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    public FocusHead? Heading(PaneId pane) => this.pages.FocusIn(pane) is { } focus && this.tree.Tree.Find(focus.Item) is { } item
        ? new FocusHead(focus.Page.Name, item.Title, Opener.OfTheTitle(focus.Page), this.lines.Value.Of(Opener.OfTheTitle(focus.Page)) is not null, item.Note)
        : null;
}
