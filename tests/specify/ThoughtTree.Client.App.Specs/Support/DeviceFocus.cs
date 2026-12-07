using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing.Outline;
using FieldWritten = ThoughtTree.Client.App.Focus.Writing;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    private readonly Stack<NodeKey> history = new();

    public ItemMenu ItemMenu => this.screen.ItemMenu;

    public string? Heading => this.screen.Focus?.Heading.Text;

    public FieldRevision? HeadingRevision => this.screen.Focus?.HeadingRevision;

    public string? Note => this.screen.Focus?.Note.Text;

    public Writing? Writing => this.screen.Focus?.Writing;

    public string? Branch => this.screen.Focus is { } page ? OutlineText.Of(Lines(page.Branch, 0)) : null;

    public string? NoteShownUnder(string title) =>
        AllNodes(this.screen.Focus?.Branch ?? this.screen.Nodes).SingleOrDefault(node => node.Title.Text == title)?.Note.Text;

    public PasteQuestion? PasteQuestion => this.screen.Focus?.Paste;

    public int? HeadingsInPaste => this.screen.Focus?.HeadingsInPaste.Value;

    public ScrollOffset? ScrollToRestore => this.screen.ScrollToRestore;

    public ScreenMode Mode => this.screen.Mode;

    public Device OpenItemMenu() => this.Do(this.screen.OpenItemMenu);

    public Device CloseItemMenu() => this.Do(this.screen.CloseItemMenu);

    public Device Focus(string title) => this.SelectItem(title).ChooseFocusAt(ScrollOffset.Top);

    public Device SelectItem(string title) => this.Selected == title ? this : this.Tap(title);

    public Device ChooseFocusAt(ScrollOffset outlineScroll)
    {
        this.screen.FocusSelected(outlineScroll);
        if (this.screen.Focus is { } page)
        {
            this.history.Push(page.Key);
        }

        return this;
    }

    public Device GoBack()
    {
        this.history.Pop();
        this.screen.ShowFocus(this.history.Count > 0 ? this.history.Peek() : null);
        return this;
    }

    public Device TypeInNote(string text)
    {
        foreach (var character in text)
        {
            this.screen.WriteNote(new NoteText((this.Note ?? "") + character));
        }

        return this;
    }

    public Device InsertInNoteAfter(string before, string text)
    {
        var note = this.Note ?? "";
        var rest = note[before.Length..];
        for (var typed = 1; typed <= text.Length; typed++)
        {
            this.screen.WriteNote(new NoteText(before + text[..typed] + rest));
        }

        return this;
    }

    public Device PasteInNote(string text)
    {
        this.screen.PasteIntoNote();
        this.screen.WriteNote(new NoteText((this.Note ?? "") + text));
        return this;
    }

    public Device TurnHeadingsIntoThoughts() => this.Do(this.screen.TurnHeadingsIntoThoughts);

    public Device KeepAsOneNote() => this.Do(this.screen.KeepAsOneNote);

    public Device StartWritingHeading() => this.Do(() => this.screen.StartWriting(FieldWritten.Heading));

    public Device StartWritingNote() => this.Do(() => this.screen.StartWriting(FieldWritten.Note));

    public Device LeaveNote() => this.Do(() => this.screen.LeaveWriting(FieldWritten.Note));

    public Device WriteHeading(string heading) => this.Do(() => this.screen.WriteHeading(new TitleText(heading)));

    public Device CancelHeading() => this.Do(this.screen.CancelHeading);
}
