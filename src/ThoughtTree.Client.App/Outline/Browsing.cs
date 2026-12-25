using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Import;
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

    public override ScreenState Lift(ItemId item, ScreenContext context)
    {
        if (!OutlineCommands.CanMove(context.Tree.Tree, item) || context.IsOnFocusPage())
        {
            return this;
        }

        return Dragging.Lift(item, this.Selection);
    }

    public override bool TakesASheet() => true;

    public override ScreenState Open(ArrivedFile file) => new Importing(this.Selection, file);

    public ScreenState Tap(ItemId item, ScreenContext context) => this.Selection == item ? this.Open(context) : this.Select(item);

    public Browsing Toggle(ItemId item, ScreenContext context) => this with { Selection = context.Navigator.Toggle(item, this.Selection) };

    public ScreenState OpenMore() => new MoreMenuOpen(this.Selection, Highlight<MoreEntry>.First(MoreEntries.All));

    public ScreenState Choose(MoreEntry entry, ScreenContext context) => entry switch
    {
        MoreEntry.CollapseAll => this with { Selection = context.Navigator.CollapseAll(this.Selection, context.Root) },
        MoreEntry.ExpandAll => this.ExpandAll(context),
        MoreEntry.AppLog => new ReadingAppLog(this.Selection, AppLogSheet.Of(context.Log.Lines, LogNotice.None)),
    };

    public ScreenState AddHere(ScreenContext context) =>
        EditingLine.New(context.Navigator.AddHerePlace(context.Root, this.Selection), this.Selection, context);

    public ScreenState OpenItemMenu(ScreenContext context) =>
        this.Selection is { } item ? new ItemMenuOpen(item, ItemMenu.For(NoteText.From(context.Tree.Tree.Get(item).Note), context.IsAddingItems() ? ImportEntryState.HiddenWhileAdding : ImportEntryState.Offered)) : this;

    public ScreenState OpenExport(ScreenContext context) => this.Selection is { } item ? Exporting.Of(item, context) : this;

    public ScreenState Focus(ScrollOffset outlineScroll, ScreenContext context)
    {
        if (this.Selection is not { } item)
        {
            return this;
        }

        var returnScroll = context.Focus.Current is null ? outlineScroll : ScrollOffset.Top;
        context.Focus.Open(item, returnScroll);
        return WritingInFocus.Start(Writing.Note);
    }

    public ScreenState OpenCaptureSheet(CaptureSession session, ScreenContext context) => CapturingLine.Start(session, this.Selection, context);

    public Browsing BackOnPage(ItemId page, ScrollOffset? restore) => this with { Selection = page, EnterPressedOn = null, Restore = restore };

    private Browsing ExpandAll(ScreenContext context)
    {
        context.Navigator.ExpandAll(context.Root);
        return this;
    }
}
