namespace ThoughtTree.Client.App.General;

public readonly record struct OpenThing
{
    private readonly string? text;

    private OpenThing(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static OpenThing Empty { get; } = new("");

    public string Text => this.text ?? "";

    public static OpenThing Of(string fixedName) => new(fixedName);

    public override string ToString() => this.Text;
}
