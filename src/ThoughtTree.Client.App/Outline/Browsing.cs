using ThoughtTree.Client.App.Focus;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record Browsing(ItemId? Selection, ItemId? EnterPressedOn, ScrollOffset? Restore) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Browsing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Line;

    public override ItemId? Selected => this.Selection;

    public override Writing Writing => Writing.Nothing;

    public override ScrollOffset? ScrollToRestore => this.Restore;

    public static Browsing With(ItemId? selection) => new(selection, null, null);

    public override Browsing End(ScreenContext context) => this;

    public override ScreenState Open(ScreenContext context) => this.Selection is { } item ? EditingLine.Of(item, context) : this;

    public override ScreenState Select(ItemId item) => this with { Selection = item };

    public override ScreenState PressEnter() => this with { EnterPressedOn = this.Selection };

    public override ScreenState ReleaseEnter(ScreenContext context)
    {
        var released = this with { EnterPressedOn = null };
        return this.EnterPressedOn is { } pressedOn && pressedOn == this.Selection ? released.Open(context) : released;
    }

    public override ScreenState ScrollRestored() => this with { Restore = null };
}
