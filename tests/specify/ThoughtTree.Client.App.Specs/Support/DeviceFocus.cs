using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing.Outline;
using FieldWritten = ThoughtTree.Client.App.Focus.Writing;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly Stack<NodeKey> history = new();

    public string ItemMenu => this.screen.ItemMenu.IsOpen()
        ? string.Join(", ", this.screen.ItemMenu.Entries.Select(entry => entry == this.screen.ItemMenu.Highlighted ? $"[{NameOf(entry)}]" : NameOf(entry)))
        : "closed";

    public string ItemMenuIsOpenOn => this.screen.ItemMenu.IsOpen() ? this.Selected ?? "nothing" : "nothing, it is closed";

    public IReadOnlyList<string> MenuEntries => this.screen.ItemMenu.IsOpen()
        ? [.. this.screen.ItemMenu.Entries.Select(NameOf)]
        : throw new InvalidOperationException("The item menu is closed.");

    public string? HighlightedInMenu => this.screen.ItemMenu.Highlighted is { } entry ? NameOf(entry) : null;

    public string? LinkToOpen => this.screen.ItemMenu.Entries.Select(entry => entry.Accept(new EntryReading()).Link).OfType<string>().FirstOrDefault();

    public string? FocusTitle => this.screen.Focus?.Title.Text;

    public string? FocusTitleShownAs => this.screen.Focus is { } page ? NoteMarkup.OfLine(page.FormattedTitle) : null;

    public bool ShowsOutline => this.screen.Focus is null;

    public string? Note => this.screen.Focus?.Note.Text;

    public Writing? Writing => this.screen.Focus?.Writing;

    public string? Branch => this.screen.Focus is { } page ? OutlineText.Of(Lines(page.Branch, 0)) : null;

    public PasteQuestion? PasteQuestion => this.screen.Focus?.Paste;

    public int? HeadingsInPaste => this.screen.Focus?.HeadingsInPaste.Value;

    public ScrollOffset? ScrollToRestore => this.screen.ScrollToRestore;

    public ScreenMode Mode => this.screen.Mode;

    public Device OpenItemMenu() => this.Do(this.screen.OpenItemMenu);

    public Device CloseItemMenu() => this.Do(this.screen.CloseItemMenu);

    public Device NextInMenu() => this.Do(this.screen.HighlightNextEntry);

    public Device HighlightTheLastInMenu() => this.MenuEntries.Skip(1).Aggregate(this, (device, _) => device.NextInMenu());

    public Device PreviousInMenu() => this.Do(this.screen.HighlightPreviousEntry);

    public Device Focus(string title) => this.SelectItem(title).ChooseFocusAt(ScrollOffset.Top);

    public Device SelectItem(string title) => this.Selected == title ? this : this.Tap(title);

    public Device ChooseFocusAt(ScrollOffset outlineScroll)
    {
        _ = this.screen.FocusSelectedAsync(() => Task.FromResult(outlineScroll));
        if (this.screen.Focus is { } page)
        {
            this.history.Push(page.Key);
        }

        return this;
    }

    public Device TypeInNote(string text)
    {
        foreach (var character in text)
        {
            this.ReportTyped((this.Note ?? "") + character);
        }

        return this;
    }

    public Device InsertInNoteAfter(string before, string text)
    {
        var note = this.Note ?? "";
        var rest = note[before.Length..];
        for (var typed = 1; typed <= text.Length; typed++)
        {
            this.ReportTyped(before + text[..typed] + rest);
        }

        return this;
    }

    public Device PasteInNote(string text)
    {
        var note = (this.Note ?? "") + text;
        return this.Report(new NoteReport.Pasted(new NoteText(note), CursorAtEnd(note)));
    }

    public Device TurnHeadingsIntoThoughts() => this.Do(this.screen.TurnHeadingsIntoItems);

    public Device KeepAsOneNote() => this.Do(this.screen.KeepAsOneNote);

    public Device StartWritingTitle() => this.Do(() => this.screen.StartWriting(FieldWritten.Title));

    public Device StartWritingNote() => this.Report(new NoteReport.Focused(new NoteText(this.Note ?? ""), CursorAtEnd(this.Note ?? "")));

    public Device LeaveNote() => this.Report(new NoteReport.Blurred());

    public Device WriteTitle(string title) => this.Do(() => this.screen.WriteTitle(new TitleText(title)));

    public Device CancelTitle() => this.Do(this.screen.CancelTitle);

    public Device LeavePage() => this.Do(this.screen.LeavePage);

    public Device ReturnToPage(KeyboardReturn keyboard) => this.Do(() => this.screen.ReturnToPage(keyboard));

    private static TextRange CursorAtEnd(string note) => TextRange.Cursor(new TextPosition(note.Length));

    private Device Report(NoteReport report) => this.Do(() => this.formatting.Report(this.screen, report));

    private void ReportTyped(string note) => this.Report(new NoteReport.Typed(new NoteText(note), CursorAtEnd(note)));

    private static string NameOf(ItemMenuEntry entry) => entry.Accept(new EntryReading()).Name;

    private sealed class EntryReading : IItemMenuEntryVisitor<(string Name, string? Link)>
    {
        public (string Name, string? Link) VisitFocus() => ("Focus", null);

        public (string Name, string? Link) VisitOpenLink(LinkTarget target) => ("Open link", target.Href(key => key.Value));

        public (string Name, string? Link) VisitOffered(IUserCommand command) => (command.Name.Text, null);

        public (string Name, string? Link) VisitImport() => ("Import", null);
    }
}
