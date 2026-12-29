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

    public string Drawing => this.drawing ?? "";

    public static BarIconShape Of(string drawing) => new(drawing);
}
