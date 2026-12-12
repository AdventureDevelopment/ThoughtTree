using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record MoreMenuOpen(ItemId? Selection, MoreMenuState Menu) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Line;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override MoreMenuState More => this.Menu;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState HighlightNextMoreEntry() => this with { Menu = this.Menu.Next() };

    public override ScreenState HighlightPreviousMoreEntry() => this with { Menu = this.Menu.Previous() };

    public override ScreenState CloseMore() => Browsing.With(this.Selection);
}
