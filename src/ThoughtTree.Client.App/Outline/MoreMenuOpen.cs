using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record MoreMenuOpen(ItemId? Selection, MoreHighlight Highlight) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Line;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override MoreMenu More => MoreMenu.Open;

    public override MoreEntry? HighlightedMoreEntry => this.Highlight.Entry;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState HighlightNextMoreEntry() => this with { Highlight = this.Highlight.Next() };

    public override ScreenState HighlightPreviousMoreEntry() => this with { Highlight = this.Highlight.Previous() };

    public override ScreenState CloseMore() => Browsing.With(this.Selection);
}
