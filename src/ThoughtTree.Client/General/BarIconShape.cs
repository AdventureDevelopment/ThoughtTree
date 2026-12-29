namespace ThoughtTree.Client.General;

public readonly record struct BarIconShape
{
    private readonly string? drawing;

    private BarIconShape(string drawing)
    {
        ArgumentNullException.ThrowIfNull(drawing);
        this.drawing = drawing;
    }

    public static BarIconShape Empty { get; } = new("");

    public static BarIconShape Plus { get; } = new(Drawings.Plus);

    public static BarIconShape Outdent { get; } = new(Drawings.Outdent);

    public static BarIconShape Indent { get; } = new(Drawings.Indent);

    public static BarIconShape MoveUp { get; } = new(Drawings.MoveUp);

    public static BarIconShape MoveDown { get; } = new(Drawings.MoveDown);

    public static BarIconShape Done { get; } = new(Drawings.Done);

    public static BarIconShape More { get; } = new(Drawings.More);

    public static BarIconShape Focus { get; } = new(Drawings.Focus);

    public static BarIconShape OpenLink { get; } = new(Drawings.OpenLink);

    public static BarIconShape Back { get; } = new(Drawings.Back);

    public static BarIconShape Capture { get; } = new(Drawings.Capture);

    public static BarIconShape Import { get; } = new(Drawings.Import);

    public static BarIconShape Close { get; } = new(Drawings.Close);

    public string Drawing => this.drawing ?? "";

    public static BarIconShape Of(string drawing) => new(drawing);
}
