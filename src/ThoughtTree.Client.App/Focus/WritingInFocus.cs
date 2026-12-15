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
        field == this.Field && !this.Pending.WaitsForAnswer() ? this.End(context) : this;

    public override ScreenState ConfirmTitle(ScreenContext context) => this.End(context);

    public override ScreenState CancelTitle(ScreenContext context)
    {
        context.Focus.CancelTitle();
        return Browsing.With(null);
    }

    public override ScreenState LeavePage(ScreenContext context)
    {
        switch (this.Field)
        {
            case Writing.Note when !this.Pending.WaitsForAnswer():
                context.Focus.Store();
                break;
            case Writing.Note:
            case Writing.Title:
            case Writing.Nothing:
                break;
        }

        return this;
    }

    public override ScreenState ReturnToPage(KeyboardReturn keyboard, ScreenContext context) => (this.Field, keyboard) switch
    {
        (Writing.Note, KeyboardReturn.Closed) when !this.Pending.WaitsForAnswer() => this.End(context),
        (Writing.Note or Writing.Title or Writing.Nothing, KeyboardReturn.Usable or KeyboardReturn.Closed) => this,
    };

    public override ScreenState PasteIntoNote() => this with { Pending = PendingPaste.Expected };

    public override ScreenState WriteNote(NoteText draft, ScreenContext context) => this with { Pending = this.Pending.AfterWriting(draft, context.Focus) };

    public override ScreenState TurnHeadingsIntoItems(ScreenContext context) => this.Answer(context.Focus.TurnHeadingsIntoItems);

    public override ScreenState KeepAsOneNote(ScreenContext context) => this.Answer(context.Focus.KeepAsOneNote);

    private WritingInFocus Answer(Action<PendingPaste.Asked> answer) => this with { Pending = this.Pending.Answer(answer) };
}
