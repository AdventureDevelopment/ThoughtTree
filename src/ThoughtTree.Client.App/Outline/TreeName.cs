using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

public readonly record struct TreeName
{
    private readonly string? text;

    public TreeName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static TreeName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public bool IsEmpty() => this.Text.Length == 0;

    public override string ToString() => this.Text;

    internal static TreeName From(Title title) => new(title.Text);
}
