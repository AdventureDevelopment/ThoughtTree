using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record Dragging(ItemId Item, Landing? Landing, ItemId? SelectionBefore) : KeptState
{
    public override ScreenMode Mode => ScreenMode.Dragging;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Line;

    public override ItemId? Selected => null;

    public override Writing Writing => Writing.Nothing;

    public static Dragging Lift(ItemId item, ItemId? selection) => new(item, null, selection);

    public override Browsing End(ScreenContext context) => Browsing.With(this.SelectionBefore);

    public override ScreenState Cancel(ScreenContext context) => this.End(context);

    public override ScreenState Hover(DragPosition position, ScreenContext context) => this with { Landing = position.LandingOf(this.Item, context) };

    public override ScreenState Rest(ItemId row, ScreenContext context)
    {
        if (this.Landing is { } landing && landing.IsInside(row))
        {
            context.Navigator.Reveal(landing.Place);
        }

        return this;
    }

    public override ScreenState Drop(ScreenContext context)
    {
        if (this.Landing is not { } landing)
        {
            return this.End(context);
        }

        context.Tree.Move(this.Item, landing.Place);
        context.Navigator.Reveal(landing.Place);
        context.Show(new MoveMessage(TargetOf(landing.Place, context.Tree.Tree)));
        return Browsing.With(this.Item);
    }

    public override NodeState StateOf(ItemId item) => item == this.Item ? NodeState.Lifted : this.Landing?.StateOf(item) ?? NodeState.Plain;

    private static TitleText TargetOf(Place place, Tree tree) => place.Parent is { } parent ? PlainTitles.Of(tree.Get(parent).Title) : TitleText.From(tree.Name);
}
