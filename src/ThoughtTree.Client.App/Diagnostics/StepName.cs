namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct StepName
{
    private readonly string? text;

    public StepName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static StepName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => this.Text;
}
