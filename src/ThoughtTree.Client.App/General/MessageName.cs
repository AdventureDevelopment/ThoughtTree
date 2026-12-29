namespace ThoughtTree.Client.App.General;

public readonly record struct MessageName
{
    private readonly string? text;

    private MessageName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static MessageName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public static MessageName Of(string kind) => new(kind);

    public override string ToString() => this.Text;
}
