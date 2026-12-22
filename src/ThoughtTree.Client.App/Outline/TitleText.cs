using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public readonly record struct TitleText
{
    private readonly string? text;

    public TitleText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static TitleText Empty { get; } = new("");

    public static TitleText Space { get; } = new(" ");

    public string Text => this.text ?? "";

    public bool IsEmpty() => this.Text.Length == 0;

    public TitleText WithoutMarkers() => MarkdownReader.WithoutMarkers(this);

    public override string ToString() => this.Text;

    internal static TitleText From(Title title) => new(title.Text);

    internal static TitleText PlainFrom(Title title) => From(title).WithoutMarkers();

    internal TitleText WithoutLineBreaks() => new(this.Text.ReplaceLineEndings(""));

    internal Title ToTitle() => new(this.Text);
}
