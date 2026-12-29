namespace ThoughtTree.Client.App.General;

public readonly record struct CommandName
{
    private readonly string? text;

    private CommandName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static CommandName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public static CommandName Of(string areaAndAction) => new(areaAndAction);

    public override string ToString() => this.Text;
}
