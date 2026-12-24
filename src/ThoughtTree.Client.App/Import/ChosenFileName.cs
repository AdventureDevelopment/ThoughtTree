namespace ThoughtTree.Client.App.Import;

public readonly record struct ChosenFileName
{
    private readonly string? text;

    public ChosenFileName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static ChosenFileName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => $"File name of {this.Text.Length} characters";
}
