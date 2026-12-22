using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

public sealed partial class Device
{
    public string TitleShownAs(string title) => NoteMarkup.OfLine(this.ShownNodeTitled(title).FormattedTitle);

    public string NoteMarkupUnder(string title) => NoteMarkup.Of(this.ShownNodeTitled(title).FormattedNote);

    public string NoteTextUnder(string title) => NoteMarkup.TextOf(this.ShownNodeTitled(title).FormattedNote);

    public string OutlineNoteTextUnder(string title) => NoteMarkup.TextOf(NodeTitled(this.screen.Nodes, title).FormattedNote);

    private static OutlineNode NodeTitled(IReadOnlyList<OutlineNode> nodes, string title) => AllNodes(nodes).Single(node => node.Title.Text == title);

    private OutlineNode ShownNodeTitled(string title) => NodeTitled(this.screen.Focus?.Branch ?? this.screen.Nodes, title);
}
