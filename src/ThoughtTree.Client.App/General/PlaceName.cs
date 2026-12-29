namespace ThoughtTree.Client.App.General;

public readonly record struct PlaceName
{
    private readonly string? text;

    private PlaceName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static PlaceName Empty { get; } = new("");

    public static PlaceName OverThePage { get; } = new("over-the-page");

    public string Text => this.text ?? "";

    public static PlaceName Of(string fixedName) => new(fixedName);

    public static PlaceName InTheSheet(SheetName sheet) => new($"sheet-{sheet.Text}");

    public override string ToString() => this.Text;
}
