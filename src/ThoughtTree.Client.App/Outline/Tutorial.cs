using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Outline;

public sealed record Tutorial
{
    internal Tutorial(IReadOnlyList<ReadableItem> items)
    {
        this.Items = items;
    }

    internal IReadOnlyList<ReadableItem> Items { get; }

    public static Tutorial From(NoteText document) => MarkdownDocument.Read(document.Text).Accept(new TutorialReader());

    public override string ToString() => $"Tutorial with {this.Items.Count} items";
}
