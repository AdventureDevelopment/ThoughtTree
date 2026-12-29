namespace ThoughtTree.Client.App.General;

public readonly record struct MessageWords
{
    private readonly string? text;

    public MessageWords(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static MessageWords Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"Words of {this.Text.Length} characters";
}
