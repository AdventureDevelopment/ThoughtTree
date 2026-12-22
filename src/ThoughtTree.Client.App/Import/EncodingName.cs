namespace ThoughtTree.Client.App.Import;

public readonly record struct EncodingName
{
    private readonly string? text;

    public EncodingName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static EncodingName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"Encoding name of {this.Text.Length} characters";
}
