using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Focus;

internal sealed record WritingInFocus(Writing Field, PendingPaste Pending) : ScreenState
{
    public override ScreenMode Mode => ScreenMode.Writing;

    public override KeyboardTarget KeyboardTarget => KeyboardTarget.Line;

    public override ItemId? Selected => null;

    public override Writing Writing => this.Field;

    public override PendingPaste Paste => this.Pending;

    public static WritingInFocus Start(Writing field) => new(field, PendingPaste.None);

    public override Browsing End(ScreenContext context)
    {
        context.Focus.Save();
        return Browsing.With(null);
    }

    public override ScreenState StartWriting(Writing field, ScreenContext context) => this with { Field = field };

    public override ScreenState LeaveWriting(Writing field, ScreenContext context) =>
        field == this.Field && this.Pending is not AskedPaste ? this.End(context) : this;

    public override ScreenState ConfirmTitle(ScreenContext context) => this.End(context);

    public override ScreenState CancelTitle(ScreenContext context)
    {
        context.Focus.CancelTitle();
        return Browsing.With(null);
    }

    public override ScreenState PasteIntoNote() => this with { Pending = PendingPaste.Expected };

    public override ScreenState WriteNote(NoteText draft, ScreenContext context) => this with { Pending = context.Focus.WriteNote(draft, this.Pending) };

    public override ScreenState TurnHeadingsIntoItems(ScreenContext context)
    {
        if (this.Pending is not AskedPaste asked)
        {
            return this;
        }

        context.Focus.TurnHeadingsIntoItems(asked);
        return this with { Pending = PendingPaste.None };
    }

    public override ScreenState KeepAsOneNote(ScreenContext context)
    {
        if (this.Pending is not AskedPaste asked)
        {
            return this;
        }

        context.Focus.KeepAsOneNote(asked);
        return this with { Pending = PendingPaste.None };
    }
}
