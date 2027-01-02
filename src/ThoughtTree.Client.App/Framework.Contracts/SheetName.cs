namespace ThoughtTree.Client.App.Framework.Contracts;

public readonly record struct SheetName
{
    private readonly string? text;

    private SheetName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static SheetName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public static SheetName Of(string fixedName) => new(fixedName);

    public override string ToString() => this.Text;
}
