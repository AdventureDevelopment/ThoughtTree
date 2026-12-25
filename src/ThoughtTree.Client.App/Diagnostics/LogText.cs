namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogText
{
    private readonly string? text;

    public LogText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static LogText Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"Log of {this.Text.Length} characters";
}
