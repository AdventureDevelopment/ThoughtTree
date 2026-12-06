using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

/// <summary>The text of a title as the screen shows it or the user types it.</summary>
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

    public override string ToString() => this.Text;

    internal bool HasLineBreak() => this != this.WithoutLineBreaks();

    internal TitleText WithoutLineBreaks() => new(this.Text.ReplaceLineEndings(""));

    internal static TitleText From(Title title) => new(title.Text);

    internal Title ToTitle() => new(this.Text);
}
