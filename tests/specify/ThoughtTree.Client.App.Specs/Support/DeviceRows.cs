using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public string TitleShownAs(string title) => NoteMarkup.OfLine(this.ShownNodeTitled(title).FormattedTitle);

    public string? FocusTitleShownAs => this.screen.Focus is { } page ? NoteMarkup.OfLine(page.FormattedTitle) : null;

    public string NoteLineUnder(string title) => NoteMarkup.Of(this.ShownNodeTitled(title).FormattedNote);

    public string? NoteShownUnder(string title) =>
        AllNodes(this.screen.Focus?.Branch ?? this.screen.Nodes).SingleOrDefault(node => node.Title.Text == title) is { } node
            ? NoteMarkup.TextOf(node.FormattedNote)
            : null;

    public string? SavedNoteLineOf(string title) =>
        AllNodes(this.screen.Nodes).SingleOrDefault(node => node.Title.Text == title) is { } node ? NoteMarkup.TextOf(node.FormattedNote) : null;

    private OutlineNode ShownNodeTitled(string title) => AllNodes(this.screen.Focus?.Branch ?? this.screen.Nodes).Single(node => node.Title.Text == title);
}
