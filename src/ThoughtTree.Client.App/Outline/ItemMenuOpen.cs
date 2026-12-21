using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record ItemMenuOpen(ItemId Selection, ItemMenu.Open Menu) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.ItemMenu;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override ItemMenu ItemMenu => this.Menu;

    public override Browsing End(ScreenContext context) => Browsing.With(this.Selection);

    public override ScreenState HighlightNextEntry() => this with { Menu = this.Menu.HighlightNext() };

    public override ScreenState HighlightPreviousEntry() => this with { Menu = this.Menu.HighlightPrevious() };

    public override ScreenState CloseItemMenu() => Browsing.With(this.Selection);
}
