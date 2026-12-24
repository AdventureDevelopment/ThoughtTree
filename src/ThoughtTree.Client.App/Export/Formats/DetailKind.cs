namespace ThoughtTree.Client.App.Export.Formats;

public readonly record struct DetailKind
{
    private readonly string? text;

    public DetailKind(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static DetailKind Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"Kind of detail of {this.Text.Length} characters";
}
