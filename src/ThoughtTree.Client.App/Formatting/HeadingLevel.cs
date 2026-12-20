namespace ThoughtTree.Client.App.Formatting;

public readonly record struct HeadingLevel
{
    private const int Highest = 1;
    private const int Deepest = 6;

    public HeadingLevel(int value)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, Highest);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, Deepest);
        this.Value = value;
    }

    public int Value { get; }
}
