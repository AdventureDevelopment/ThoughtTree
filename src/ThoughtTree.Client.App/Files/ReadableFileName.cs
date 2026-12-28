namespace ThoughtTree.Client.App.Files;

public readonly record struct ReadableFileName
{
    private readonly string? text;

    public ReadableFileName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static ReadableFileName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"File name of {this.Text.Length} characters";
}
